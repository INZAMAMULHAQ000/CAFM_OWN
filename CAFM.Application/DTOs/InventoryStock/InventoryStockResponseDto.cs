namespace CAFM.Application.DTOs.InventoryStock
{
    public class InventoryStockResponseDto
    {
        public Guid Id { get; set; }
        public Guid SparePartId { get; set; }
        public string SparePartName { get; set; } = string.Empty;
        public string SparePartCode { get; set; } = string.Empty;
        public string SpareCategoryName { get; set; } = string.Empty;
        public Guid LocationId { get; set; }
        public string LocationName { get; set; } = string.Empty;
        public int QuantityOnHand { get; set; }
        public DateTime LastUpdatedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}