using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KiberStrazh.Infrastructure.Data.Models
{
    public class Application
    {
        [Key]
        [Comment("Id of the application")]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [Required]
        [StringLength(350)]
        [Comment("Name of the application")]
        public string Name { get; set; }

        [StringLength(300)]
        [Comment("Name of the publisher")]
        public string? Publisher { get; set; }

        public ICollection<ProcessRecord> ProcessRecords { get; set; } = new List<ProcessRecord>();
    }
}
