using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedLibrary
{
    public class Job
    {
        public int JobId { get; set; }
        public int RequesterClientId { get; set; }
        public int CompletorClientId { get; set; }
        public string Script { get; set; }
        public string Result { get; set; }
        public string Status { get; set; }
        public byte[] Hash { get; set; }    
    }
}
