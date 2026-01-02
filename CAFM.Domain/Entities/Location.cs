using System;
using System.ComponentModel.DataAnnotations;
using CAFM.Domain.Common;

namespace CAFM.Domain.Entities
{
    public class Location : BaseEntity
    {
        public Guid FloorId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public double AreaSqFt { get; set; }

        public Floor? Floor { get; set; }
        public virtual ICollection<InventoryStock> InventoryStocks { get; set; } = new List<InventoryStock>();
    }
}
