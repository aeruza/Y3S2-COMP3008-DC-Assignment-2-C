using IronPython.Hosting;
using IronPython.Hosting;
using Microsoft.Scripting.Hosting;
using Microsoft.Win32;
using Newtonsoft.Json;
using RestSharp;
using SharedLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.ServiceModel;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using static IronPython.Modules._ast;


namespace ClientApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        ServiceHost host;
        private ServerInterface foob;
        private int currentPort;
        private string baseUrl = "http://localhost:5150";
        private int currentId;
        private int jobsDone = 0;
        private string jobStatus = "Available";
        private bool running = true;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void connectServer()
        {
            NetTcpBinding tcp = new NetTcpBinding();

            host = new ServiceHost(typeof(Server));

            host.AddServiceEndpoint(typeof(ServerInterface), tcp,
                "net.tcp://localhost:" + currentPort + "/Server");
            host.Open();
            Console.WriteLine("Server Online");
            Console.ReadLine();

            while (running) { }
            host.Close();
        }

        private void startNetwork()
        {
            RestClient restClient;
            restClient = new RestClient(baseUrl);

            RestRequest request = new RestRequest("/api/client", Method.Get);
            RestResponse response = restClient.Execute(request);

            IEnumerable<Client> clients = JsonConvert.DeserializeObject<IEnumerable<Client>>(response.Content);

            while(true)
            {
                foreach (Client client in clients)
                {
                    if (client.Port != currentPort) // skip own client
                    {
                        try
                        {
                            ChannelFactory<ServerInterface> foobFactory;
                            NetTcpBinding tcp = new NetTcpBinding();
                            string URL = "net.tcp://localhost:" + client.Port + "/Server";
                            foobFactory = new ChannelFactory<ServerInterface>(tcp, URL);
                            foob = foobFactory.CreateChannel();

                            Job job = foob.GetJob();

                            if (job != null)
                            {
                                jobStatus = "In Progress";
                                RefreshView();

                                // Threaded Loading of Job
                                Dispatcher.Invoke(() =>
                                {
                                    TxtCurrentStatus.Text = jobStatus;
                                    TxtResults.Text = $"Processing job {job.JobId}...\n";
                                });

                                // Hashing validation
                                byte[] encodedBytes = Convert.FromBase64String(job.Script);
                                byte[] hash = SHA256.Create().ComputeHash(encodedBytes);

                                if (hash.SequenceEqual(job.Hash))
                                {
                                    string textBytes = Encoding.UTF8.GetString(encodedBytes);

                                    try
                                    {
                                        // Execute python script
                                        ScriptEngine engine = Python.CreateEngine();
                                        ScriptScope scope = engine.CreateScope();
                                        engine.Execute(textBytes, scope);
                                        dynamic function = scope.GetVariable("main");

                                        string scriptResult = function().ToString();

                                        Thread.Sleep(1000);
                                        foob.PushResult(job.JobId, scriptResult);
                                        jobStatus = "Done";
                                        RefreshView();

                                        jobsDone++;

                                        Dispatcher.Invoke(() =>
                                        {
                                            TxtCurrentStatus.Text = jobStatus;
                                            TxtJobsCompleted.Text = jobsDone.ToString();
                                            TxtResults.Text = scriptResult;
                                            TxtActivityLog.Text += $"Job {job.JobId} processed and completed\n";
                                        });

                                        Thread.Sleep(1000);

                                        jobStatus = "Available";
                                        RefreshView();
                                    }
                                    catch (Exception ex)
                                    {
                                        Dispatcher.Invoke(() =>
                                        {
                                            TxtResults.Text = $"Job {job.JobId} failed: {ex.Message}\n";
                                            TxtActivityLog.Text += $"Job {job.JobId} execution failed: {ex.Message}\n";
                                        });
                                        jobStatus = "Available";
                                        RefreshView();
                                    }
                                }
                                else
                                {
                                    Dispatcher.Invoke(() =>
                                    {
                                        TxtResults.Text = $"Job {job.JobId} failed hash validation\n";
                                        TxtActivityLog.Text += $"Job {job.JobId} failed hash validation\n";
                                    });
                                    jobStatus = "Available";
                                    RefreshView();
                                }
                            }

                            Dispatcher.Invoke(() =>
                            {
                                TxtCurrentStatus.Text = jobStatus;
                            });

                            // Close the channel properly
                            ((IClientChannel)foob).Close();
                            foobFactory.Close();
                        }
                        catch (TaskCanceledException e)
                        {
                            response = restClient.Execute(request);
                            clients = JsonConvert.DeserializeObject<IEnumerable<Client>>(response.Content);
                        }
                        catch (Exception ex)
                        {
                            Dispatcher.Invoke(() =>
                            {
                                TxtActivityLog.Text += $"Connection error to client {client.Port}: {ex.Message}\n";
                            });
                        }
                    }

                    try
                    {
                        Dispatcher.Invoke(() =>
                        {
                            foreach (var job in GlobalJobs.Jobs)
                            {
                                if (job.Status.Equals("Done") && !string.IsNullOrEmpty(job.Result))
                                {
                                    job.Status = "Output Shown";
                                    //TxtResults.Text = $"Job {job.JobId} result: {job.Result}\n";
                                }
                            }

                            TxtJobsCompleted.Text = jobsDone.ToString();
                        });
                    }
                    catch (TaskCanceledException)
                    {
                        response = restClient.Execute(request);
                        clients = JsonConvert.DeserializeObject<IEnumerable<Client>>(response.Content);
                    }
                    catch (Exception e)
                    {
                        MessageBox.Show(e.Message);
                        response = restClient.Execute(request);
                        clients = JsonConvert.DeserializeObject<IEnumerable<Client>>(response.Content);
                    }

                    response = restClient.Execute(request);
                    clients = JsonConvert.DeserializeObject<IEnumerable<Client>>(response.Content);

                    Thread.Sleep(1000);
                }
            }
        }

        private void RefreshView()
        {
            // Fetch Clients and update View
            try
            {
                RestClient client = new RestClient(baseUrl);

                RestRequest request = new RestRequest("/api/client/" + currentId, Method.Get);
                RestResponse response = client.Execute(request);

                Client c = JsonConvert.DeserializeObject<Client>(response.Content);
                c.JobsDone = jobsDone;
                c.Status = jobStatus;

                request = new RestRequest("/api/client/" + currentId, Method.Put);
                request.AddJsonBody(c);

                response = client.Execute(request);
            }
            catch (Exception) { }
        }

        // https://stackoverflow.com/questions/10315188/open-file-dialog-and-select-a-file-using-wpf-controls-and-c-sharp
        private void BtnBrowseFile_Click(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFileDialog ofd = new Microsoft.Win32.OpenFileDialog();

            ofd.DefaultExt = ".py";
            ofd.Filter = "Python Files (*.py)|*.py";

            Nullable<bool> result = ofd.ShowDialog();

            if (result == true)
            {
                string filename = ofd.FileName;
                string pythonCode = File.ReadAllText(filename);

                Dispatcher.Invoke(() =>
                {
                    TxtPythonCode.AppendText(pythonCode);
                });
            }
        }

        private void ConnectionBtn_Click(object sender, RoutedEventArgs e)
        {
            string value = TxtPort.Text;
            try
            {
                int port = Int32.Parse(value);
            } catch (Exception)
            {
                MessageBox.Show("Please enter a valid port number.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            currentPort = Int32.Parse(value);

            // Register Client with Server - Check if there's a duplicate Port
            RestClient client = new RestClient(baseUrl);
            RestRequest request = new RestRequest("/api/client", Method.Get);
            RestResponse response = client.Execute(request);

            IEnumerable<Client> clients = JsonConvert.DeserializeObject<IEnumerable<Client>>(response.Content);

            if (clients != null)
            {
                foreach (Client c in clients)
                {
                    if (c.Port == currentPort)
                    {
                        // Dupe found
                        MessageBox.Show("Port number in use.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                }
            }

            Client newClient = new Client
            {
                IpAddress = "128.0.0.256",
                Port = currentPort,
                JobsDone = 0,
                Status = "Available"
            };

            // Register Client
            request = new RestRequest("/api/client", Method.Post);
            request.AddJsonBody(newClient);

            response = client.Execute(request);

            if (response.StatusCode != HttpStatusCode.Created)
            {
                MessageBox.Show("Can't connect to Database! " + response.StatusCode);
                return;
            }


            Client loggedClient = JsonConvert.DeserializeObject<Client>(response.Content);
            currentId = loggedClient.ClientId;

            Thread serverThread = new Thread(new ThreadStart(connectServer));
            serverThread.Start();

            Thread networkingThread = new Thread(new ThreadStart(startNetwork));
            networkingThread.Start();

            ConnectionView.Visibility = Visibility.Hidden;
            ClientView.Visibility = Visibility.Visible;
        }

        private void BtnSubmitJob_Click(object sender, RoutedEventArgs e)
        {
            Job job = new Job();
            job.JobId = GlobalJobs.Jobs.Count;
            job.Status = "Pending";

            String script = TxtPythonCode.Text;
            if(string.IsNullOrEmpty(script))
            {
                MessageBox.Show("Please enter a Python script before submitting a job.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if(!script.Contains("def main():"))
            {
                MessageBox.Show("The Python script must contain a 'main' function using `def main()`", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            byte[] scriptBytes = Encoding.UTF8.GetBytes(script);
            job.Script = Convert.ToBase64String(scriptBytes);
            job.Hash = SHA256.Create().ComputeHash(scriptBytes);
            
            GlobalJobs.Jobs.Add(job);

            try
            {
                ChannelFactory<ServerInterface> localFactory;
                NetTcpBinding tcp = new NetTcpBinding();
                string URL = "net.tcp://localhost:" + currentPort + "/Server";
                localFactory = new ChannelFactory<ServerInterface>(tcp, URL);
                ServerInterface localServer = localFactory.CreateChannel();
                
                localServer.AddJob(job);
                TxtActivityLog.Text += $"Job {job.JobId} submitted to server for processing\n";
                TxtResults.Text = $"Job {job.JobId} submitted. Waiting for processing...\n";
                
                // Close the channel properly
                ((IClientChannel) localServer).Close();
                localFactory.Close();
            }
            catch (Exception ex)
            {
                TxtResults.Text = $"Error submitting job to server: {ex.Message}";
                TxtActivityLog.Text += $"Failed to submit Job {job.JobId} to server: {ex.Message}\n";
            }
        }

        private void Disconnect(object sender, CancelEventArgs e)
        {
            RestClient client = new RestClient(baseUrl);
            RestRequest request = new RestRequest("/api/client/" + currentId, Method.Delete);
            RestResponse response = client.Execute(request);
        }
    }
}
