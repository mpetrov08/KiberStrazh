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
    public class PairingRequest
    {
        [Key]
        [Comment("Id of the pairing request")]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [Comment("Id of the device")]
        public string? DeviceId { get; set; }

        [ForeignKey(nameof(DeviceId))]
        public Device? Device { get; set; }

        [Required]
        [Comment("Hash code of the request")]
        public string CodeHash { get; set; }

        [Required]
        [StringLength(200)]
        [Comment("Name of the machine")]
        public string MachineName { get; set; }

        [Required]
        [Comment("When the request is created")]
        public DateTime CreatedAt { get; set; }

        [Required]
        [Comment("When the request expires")]
        public DateTime ExpiresAt { get; set; }

        [Comment("When the request is used")]
        public DateTime? UsedAt { get; set; }

        [Comment("When the request is rejected")]
        public DateTime? RejectedAt { get; set; }

        [Comment("Protected agent token waiting for delivery")]
        public string? ProtectedToken { get; set; }

        [Comment("When the agent receives its token")]
        public DateTime? TokenDeliveredAt { get; set; }

        [Timestamp]
        public byte[] RowVersion { get; set; } = null!;
    }
}
