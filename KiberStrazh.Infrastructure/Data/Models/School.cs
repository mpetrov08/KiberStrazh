using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KiberStrazh.Infrastructure.Data.Models
{
    public class School
    {
        [Key]
        [Comment("School`s Id")]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [Required]
        [StringLength(50)]
        [Comment("School`s MonCode")]
        public string MonCode { get; set; }

        [Required]
        [StringLength(500)]
        [Comment("School`s Name")]
        public string Name { get; set; }

        [Required]
        [StringLength(300)]
        [Comment("Town")]
        public string Town { get; set; }

        [Required]
        [StringLength(300)]
        [Comment("Province")]
        public string Province { get; set; }

        [Required]
        [Comment("IsVerified")]
        public bool IsVerified { get; set; }

        public ICollection<ApplicationUser> ApplicationUsers { get; set; } = new List<ApplicationUser>();

        public ICollection<Building> Buildings { get; set; } = new List<Building>();
    }
}
