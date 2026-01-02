using CAFM.Domain.Entities;

namespace CAFM.Application.DTOs.InventoryTransaction
{
    public class UpdateInventoryTransactionDto
    {
        public Guid Id { get; set; }
        public int Quantity { get; set; }
        public string? Remarks { get; set; }
    }
}