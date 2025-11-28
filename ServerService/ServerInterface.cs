using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace ServerService
{
    [ServiceContract]
    public interface ServerInterface
    {
        // Client Operations
        [OperationContract]
        List<string> GetClients();

        [OperationContract]
        string GetClientStatus(string clientId);

        // Job Operations
        [OperationContract]
        List<string> GetJobs(string clientId);

        [OperationContract]
        void SubmitJob(string clientId, string jobData);
        
        [OperationContract]
        string RetrieveJobResult(string clientId, string jobId);

        [OperationContract]
        byte[] DownloadFile(string clientId, string fileName);
    }
}
