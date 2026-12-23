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
    public class NetworkTelemetryRecord
    {
        [Key]
        [Comment("Id of the network telemetry record")]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [Required]
        [Comment("Id of the telemetry record")]
        public string TelemetryRecordId { get; set; }

        [ForeignKey(nameof(TelemetryRecordId))]
        public TelemetryRecord TelemetryRecord { get; set; }

        [Required]
        [StringLength(200)]
        [Comment("Network interface name")]
        public string Name { get; set; }

        [StringLength(500)]
        [Comment("Network interface description")]
        public string Description { get; set; }

        [StringLength(100)]
        [Comment("Network type")]
        public string NetworkType { get; set; }

        [StringLength(50)]
        [Comment("Network interface status")]
        public string Status { get; set; }

        [Required]
        [Comment("Bytes received")]
        public long BytesReceived { get; set; }

        [Required]
        [Comment("Bytes sent")]
        public long BytesSent { get; set; }
    }
}
