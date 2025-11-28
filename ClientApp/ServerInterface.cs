using Newtonsoft.Json.Linq;
using SharedLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace ClientApp
{
    [ServiceContract]
    public interface ServerInterface
    {
        // Job Operations
        [OperationContract]
        Job GetJob();

        [OperationContract]
        void AddJob(Job job);

        [OperationContract]
        void PushResult(int jobId, string result);
    }
}
