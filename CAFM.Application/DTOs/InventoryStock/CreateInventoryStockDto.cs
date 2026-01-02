namespace CAFM.Application.DTOs.InventoryStock
{
    public class CreateInventoryStockDto
    {
        public Guid SparePartId { get; set; }
        public Guid LocationId { get; set; }
        public int QuantityOnHand { get; set; }
    }
}