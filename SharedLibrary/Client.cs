using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedLibrary
{
    public class Client
    {
        public int ClientId { get; set; }
        public string IpAddress { get; set; }
        public int Port { get; set; }
        public string Status { get; set; }
        public int JobsDone { get; set; }
    }
}
