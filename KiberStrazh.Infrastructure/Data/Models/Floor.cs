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
    public class Floor
    {
        [Key]
        [Comment("Id of the Floor")]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [Required]
        [Comment("Nuber of the floor")]
        public int FloorNumber { get; set; }

        [Required]
        [Comment("Id of the Building where the floor is")]
        public string BuildingId { get; set; }

        [ForeignKey(nameof(BuildingId))]
        public Building Building { get; set; }

        public ICollection<Room> Rooms { get; set; } = new List<Room>();
    }
}
