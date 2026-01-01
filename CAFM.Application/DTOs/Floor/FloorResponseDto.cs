using System;

namespace CAFM.Application.DTOs.Floor
{
    public class FloorResponseDto
    {
        public Guid Id { get; set; }
        public Guid BuildingId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int LevelNumber { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
