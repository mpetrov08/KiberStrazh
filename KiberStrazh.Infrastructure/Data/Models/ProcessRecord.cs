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
    public class ProcessRecord
    {
        [Key]
        [Comment("Id of the process")]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [Required]
        [Comment("Id of the device")]
        public string DeviceId { get; set; }

        [ForeignKey(nameof(DeviceId))]
        public Device Device { get; set; }

        [Required]
        [Comment("Id of the application")]
        public string ApplicationId { get; set; }

        [ForeignKey(nameof(ApplicationId))]
        public Application Application { get; set; }

        [Required]
        [Comment("Id of the process in Windows")]
        public int ProcessId { get; set; }

        [Comment("Is the app started or closed")]
        public ProcessEventType EventType { get; set; }

        [Comment("Path of the app")]
        public string? Path { get; set; }

        [StringLength(100)]
        [Comment("Username")]
        public string? UserName { get; set; }

        [Required]
        [Comment("When the process is recorded")]
        public DateTime RecordedAt { get; set; }
    }
}
