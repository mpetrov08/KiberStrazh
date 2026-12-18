using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace KiberStrazh.Infrastructure.Data.Models
{
    public class DeviceAgent
    {
        [Key]
        [Comment("Id of the DeviceAgent")]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [Required]
        [Comment("Id of the device")]
        public string DeviceId { get; set; }

        [ForeignKey(nameof(DeviceId))]
        public Device Device { get; set; }

        [Required]
        [Comment("When the agent is installed")]
        public DateTime InstalledAt { get; set; }

        [Comment("Tha last time when the agent was active")]
        public DateTime? LastSeenAt { get; set; }

        [Comment("When the installation was revoked")]
        public DateTime? RevokedAt { get; set; }

        [Required]
        [Comment("Is the agent active")]
        public bool IsActive { get; set; } = true;

        [Required]
        [Comment("The hashed token of the agent")]
        public string TokenHash { get; set; }

        public ICollection<TelemetryRecord> TelemetryRecords { get; set; } = new List<TelemetryRecord>();
    }
}
