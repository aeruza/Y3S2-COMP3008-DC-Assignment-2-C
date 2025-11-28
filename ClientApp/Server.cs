using ClientApp;
using RestSharp;
using SharedLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace ClientApp
{
    internal class Server : ServerInterface
    {
        public void AddJob(Job job)
        {
            GlobalJobs.Jobs.Add(job);
        }

        public Job GetJob()
        {
            foreach (var job in GlobalJobs.Jobs)
            {
                if(job.Status.Equals("Pending"))
                {
                    job.Status = "In Progress";
                    return job;
                }
            }
            return null;
        }

        public void PushResult(int jobId, string result)
        {
            foreach(var job in GlobalJobs.Jobs)
            {
                if(job.JobId == jobId)
                {
                    job.Result = result;
                    job.Status = "Done";
                }
            }
        }
    }
}
