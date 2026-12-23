using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KiberStrazh.Infrastructure.Data.Models
{
    public class ProcessSnapshot
    {
        [Key]
        [Comment("Id of the process snapshot")]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [Required]
        [Comment("Id of the telemetry record")]
        public string TelemetryRecordId { get; set; }

        [ForeignKey(nameof(TelemetryRecordId))]
        public TelemetryRecord TelemetryRecord { get; set; }

        [Required]
        [Comment("Process ID")]
        public int ProcessId { get; set; }

        [Required]
        [StringLength(260)]
        [Comment("Process name")]
        public string ProcessName { get; set; }

        [Required]
        [Comment("Memory usage in bytes")]
        public long MemoryUsage { get; set; }
    }
}
