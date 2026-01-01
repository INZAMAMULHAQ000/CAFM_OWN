using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using CAFM.Domain.Common;

namespace CAFM.Domain.Entities
{
    public class Client : BaseEntity
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Code { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public ICollection<Site> Sites { get; set; } = new List<Site>();
    }
}
