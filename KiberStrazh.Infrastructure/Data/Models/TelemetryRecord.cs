using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KiberStrazh.Infrastructure.Data.Models
{
    public class TelemetryRecord
    {
        [Key]
        [Comment("Id of the telemetry record")]
        public string Id { get; set; } = Guid.NewGuid().ToString(); 

        [Required]
        [Comment("When the telemetry record is recorded")]
        public DateTime RecordedAt { get; set; }

        [Required]
        [Comment("CPU percent")]
        public double CpuPercent { get; set; }

        [Required]
        [Comment("Number of logical processors")]
        public int LogicalProcessorCount { get; set; }

        [Required]
        [Comment("RAM percent")]
        public double RamPercent { get; set; }

        [Required]
        [Comment("Total RAM in bytes")]
        public long TotalRam { get; set; }

        [Required]
        [Comment("Available RAM in bytes")]
        public long AvailableRam { get; set; }

        [Required]
        [Comment("Used RAM in bytes")]
        public long UsedRam { get; set; }

        [Required]
        [Comment("Disk percent  ")]
        public double DiskPercent { get; set; }

        [Required]
        [Comment("Total disk space in bytes")]
        public long TotalDiskSpace { get; set; }

        [Required]
        [Comment("Available disk space in bytes")]
        public long AvailableDiskSpace { get; set; }

        [Required]
        [Comment("Id of the agent")]
        public string DeviceAgentId { get; set; }

        [ForeignKey(nameof(DeviceAgentId))]
        public DeviceAgent DeviceAgent { get; set; }

        public ICollection<ProcessSnapshot> ProcessSnapshots { get; set; } = new List<ProcessSnapshot>();

        public ICollection<NetworkTelemetryRecord> NetworkTelemetryRecords { get; set; } = new List<NetworkTelemetryRecord>();
    }
}
