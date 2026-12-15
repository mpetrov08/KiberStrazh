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
    public class Building
    {
        [Key]
        [Comment("Id of the School Building")]
        public string Id { get; set; }  =  Guid.NewGuid().ToString();

        [Required]
        [StringLength(100)]
        [Comment("Name of the Building")]
        public string Name { get; set; }

        [Required]
        [Comment("Id of the School")]
        public string SchoolId { get; set; }

        [ForeignKey(nameof(SchoolId))]
        public School School { get; set; }

        public ICollection<Floor> Floors { get; set; } = new List<Floor>();
    }
}
