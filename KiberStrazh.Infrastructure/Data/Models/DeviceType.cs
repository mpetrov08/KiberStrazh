using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KiberStrazh.Infrastructure.Data.Models
{
    public class DeviceType
    {
        [Key]
        [Comment("Id of the device type")]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [Required]
        [StringLength(200)]
        [Comment("Type of the device")]
        public string Name { get; set; }

        public ICollection<Device> Devices { get; set; } = new List<Device>();
    }
}
