using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KiberStrazh.Agent.Models
{
    public class NetworkInfo
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public string NetworkType { get; set; }

        public string Status { get; set; }

        public long BytesReceived { get; set; }

        public long BytesSent { get; set; }
    }
}
