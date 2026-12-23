using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KiberStrazh.Agent.Models
{
    public class AgentTelemetry
    {
        public DateTime RecordedAt { get; set; } = DateTime.UtcNow;

        public SystemInfo SystemInfo { get; set; }

        public ResourceInfo ResourceInfo { get; set; }

        public List<ProcessInfo> Processes { get; set; } = new List<ProcessInfo>();

        public List<NetworkInfo> Networks { get; set; } = new List<NetworkInfo>();
    }
}
