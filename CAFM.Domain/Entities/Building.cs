using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using CAFM.Domain.Common;

namespace CAFM.Domain.Entities
{
    public class Building : BaseEntity
    {
        public Guid SiteId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public Site? Site { get; set; }
        public ICollection<Floor> Floors { get; set; } = new List<Floor>();
    }
}
