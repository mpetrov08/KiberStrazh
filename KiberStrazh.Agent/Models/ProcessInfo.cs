using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KiberStrazh.Agent.Models
{
    public class ProcessInfo
    {
        public int ProcessId { get; set; }

        public string ProcessName { get; set; } = "";

        public long MemoryUsage { get; set; }
    }
}
