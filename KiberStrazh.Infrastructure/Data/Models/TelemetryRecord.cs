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
        [Comment("Id of the device")]
        public string DeviceId { get; set; }

        [ForeignKey(nameof(DeviceId))]
        public Device Device { get; set; }

        [Required]
        [Comment("When the telemetry record is recorded")]
        public DateTime RecordedAt { get; set; }

        [Required]
        [Comment("CPU percent")]
        public double CpuPercent { get; set; }

        [Required]
        [Comment("RAM percent")]
        public double RamPercent { get; set; }

        [Required]
        [Comment("Disk percent  ")]
        public double DiskPercent { get; set; }
    }
}
