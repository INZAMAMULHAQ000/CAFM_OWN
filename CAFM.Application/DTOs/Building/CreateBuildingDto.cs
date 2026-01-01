using System;
using System.ComponentModel.DataAnnotations;

namespace CAFM.Application.DTOs.Building
{
    public class CreateBuildingDto
    {
        [Required]
        public Guid SiteId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
    }
}
