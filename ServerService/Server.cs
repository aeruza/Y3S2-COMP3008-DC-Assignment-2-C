using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace ServerService
{
    [ServiceBehavior(ConcurrencyMode = ConcurrencyMode.Multiple, UseSynchronizationContext=false)]
    internal class Server : ServerInterface
    {
        private readonly RestClient _client = new RestClient("https://localhost:5151");

        // Client Operations
        public List<string> GetClients()
        {
            try
            {
                var request = new RestRequest($"api/client", Method.Get);
                var response = _client.Execute<List<string>>(request);

                if (response.IsSuccessful && response.Data != null)
                {
                    return response.Data;
                }
                else
                {
                    Console.WriteLine("Error fetching clients");
                }
            }
            catch (Exception) { }
        }

        public string GetClientStatus(string clientId)
        {
            return;
        }

        // Job Operations
        public List<string> GetJobs(string clientId)
        {
            return;
        }


        public void SubmitJob(string clientId, string jobData)
        {
            return;
        }

        public string RetrieveJobResult(string clientId, string jobId)
        {
            return;
        }

        public byte[] DownloadFile(string clientId, string fileName)
        {
            return;
        }
    }
}
