using Newtonsoft.Json;
using RestSharp;
using SharedLibrary;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

// Look for new clients - query web service
// for each client in the list - connect to .NET REmoting server at the ip address and port in list
// Then Query for jobs // Server.GetJobs(clientId)
namespace NetworkingService
{
    public delegate Client PollClients(); // delegate for polling clients
    public class NetworkingServer
    {
        RestClient client;
        string baseUrl = "http://localhost:5151";
        List<Client> clients;
        public NetworkingServer()
        {
            client = new RestClient(baseUrl);

            clients = new List<Client>();

            
        }

        public IEnumerable<Client> GetClients()
        {
            RestRequest request = new RestRequest("/api/clients", Method.Get);
            var response = client.Execute<List<Client>>(request);
            IEnumerable<Client> clients = JsonConvert.DeserializeObject<IEnumerable<Client>>(response.Content);
            return clients;
        }
    }
}
