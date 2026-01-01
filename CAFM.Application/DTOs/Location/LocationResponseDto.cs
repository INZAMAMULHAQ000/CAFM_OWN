using System;

namespace CAFM.Application.DTOs.Location
{
    public class LocationResponseDto
    {
        public Guid Id { get; set; }
        public Guid FloorId { get; set; }
        public string Name { get; set; } = string.Empty;
        public double AreaSqFt { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
