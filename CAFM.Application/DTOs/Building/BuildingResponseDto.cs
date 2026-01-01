using System;

namespace CAFM.Application.DTOs.Building
{
    public class BuildingResponseDto
    {
        public Guid Id { get; set; }
        public Guid SiteId { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
