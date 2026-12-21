using Microsoft.EntityFrameworkCore;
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
    public class Device
    {
        [Key]
        [Comment("Id of the device")]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [Required]
        [Comment("Id of the room, where the device is")]
        public string RoomId { get; set; }

        [ForeignKey(nameof(RoomId))]
        public Room Room { get; set; }

        [Required]
        [Comment("Id of the device type")]
        public string DeviceTypeId { get; set; }

        [ForeignKey(nameof(DeviceTypeId))]
        public DeviceType DeviceType { get; set; }

        [Required]
        [StringLength(200)]
        [Comment("Name of the device")]
        public string Name { get; set; }

        [Required]
        [StringLength(200)]
        [Comment("Default name of the machine(device)")]
        public string MachineName { get; set; }

        [Comment("When the device was active")]
        public DateTime? LastSeenAt { get; set; }

        [Required]
        [Comment("When the device was added")]
        public DateTime AddedAt { get; set; }

        [Required]
        [Comment("Is the device deleted")]
        public bool IsDeleted { get; set; }

        [Required]
        [StringLength(200)]
        [Comment("Operating system of the device")]
        public string OperatingSystem { get; set; }

        [Required]
        [StringLength(100)]
        [Comment("Operating system version")]
        public string OsVersion { get; set; }

        [Required]
        [StringLength(50)]
        [Comment("Device architecture")]
        public string Architecture { get; set; }

        public ICollection<PairingRequest> PairingRequests { get; set; } = new List<PairingRequest>();  

        public ICollection<ProcessRecord> ProcessRecords { get; set; } = new List<ProcessRecord>();

        public ICollection<Incident> Incidents { get; set; } = new List<Incident>();

        public ICollection<DeviceAgent> DeviceAgents { get; set; } = new List<DeviceAgent>();
    }
}
