using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KiberStrazh.Agent.Models
{
    public class ResourceInfo
    {
        public long TotalRam { get; set; }

        public long AvailableRam { get; set; }

        public long UsedRam { get; set; }

        public long TotalDiskSpace { get; set; }

        public long AvailableDiskSpace { get; set; }

        public float CpuUsagePercentage { get; set; }

        public int LogicalProcessorCount { get; set; }
    }
}
