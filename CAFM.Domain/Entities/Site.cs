using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using CAFM.Domain.Common;

namespace CAFM.Domain.Entities
{
    public class Site : BaseEntity
    {
        public Guid ClientId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(200)]
        public string Address { get; set; } = string.Empty;

        public Client? Client { get; set; }
        public ICollection<Building> Buildings { get; set; } = new List<Building>();
    }
}
