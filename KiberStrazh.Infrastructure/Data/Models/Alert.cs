using KiberStrazh.Infrastructure.Data.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KiberStrazh.Infrastructure.Data.Models
{
    public class Alert
    {
        [Key]
        [Comment("Id of the alert")]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [Required]
        [Comment("Id of the Incident")]
        public string IncidentId { get; set; }

        [ForeignKey(nameof(IncidentId))]
        public Incident Incident { get; set; }

        [Required]
        [StringLength(200)]
        [Comment("Name of the rule")]
        public string RuleName { get; set; }

        [Required]
        [Comment("Content of the alert")]
        public string Content { get; set; }

        [Comment("Severity of the alarm")]
        public AlertSeverity Severity { get; set; }

        [Required]
        [Comment("When the alert is created")]
        public DateTime CreatedAt { get; set; }
    }
}
