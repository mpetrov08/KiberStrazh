using KiberStrazh.Infrastructure.Data.Enums;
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
    public class Incident
    {
        [Key]
        [Comment("Id of the Incident")]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [Required]
        [Comment("Id of the device")]
        public string DeviceId { get; set; }

        [ForeignKey(nameof(DeviceId))]
        public Device Device { get; set; }

        [Required]
        [Comment("Status of the incident")]
        public IncidentStatus Status { get; set; }

        [Required]
        [Comment("Risk score of the incident")]
        public int RiskScore { get; set; }

        [Comment("When the incident is opened")]
        public DateTime OpenedAt { get; set; }

        [Comment("When the incident is closed")]
        public DateTime? ClosedAt { get; set; }

        public ICollection<Alert> Alerts { get; set; } = new List<Alert>();
    }
}
