using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using CAFM.Domain.Common;

namespace CAFM.Domain.Entities
{
    public class Floor : BaseEntity
    {
        public Guid BuildingId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public int LevelNumber { get; set; }

        public Building? Building { get; set; }
        public ICollection<Location> Locations { get; set; } = new List<Location>();
    }
}
