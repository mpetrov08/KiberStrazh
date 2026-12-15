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
    public class Room 
    {
        [Key]
        [Comment("Id of the room")]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [Required]
        [Comment("Id of the school, where the room is")]
        public string SchoolId { get; set; }

        [ForeignKey(nameof(SchoolId))]
        public School School { get; set; }

        [Required]
        [StringLength(150)]
        [Comment("Name or number of the room")]
        public string Name { get; set; }

        public ICollection<Device> Devices { get; set; } = new List<Device>();  
    }
}
