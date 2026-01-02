namespace CAFM.Application.DTOs.SparePart
{
    public class SparePartResponseDto
    {
        public Guid Id { get; set; }
        public Guid SpareCategoryId { get; set; }
        public string SpareCategoryName { get; set; } = string.Empty;
        public string PartCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Unit { get; set; } // Using int to represent UnitOfMeasure enum
        public int ReorderLevel { get; set; }
        public bool IsActive { get; set; }
        public decimal? UnitCost { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}