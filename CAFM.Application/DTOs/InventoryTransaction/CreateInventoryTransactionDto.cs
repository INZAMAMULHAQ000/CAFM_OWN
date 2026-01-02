using CAFM.Domain.Entities;

namespace CAFM.Application.DTOs.InventoryTransaction
{
    public class CreateInventoryTransactionDto
    {
        public Guid SparePartId { get; set; }
        public Guid InventoryStockId { get; set; }
        public int TransactionType { get; set; } // Using int to represent TransactionType enum
        public int Quantity { get; set; }
        public int ReferenceType { get; set; } // Using int to represent ReferenceType enum
        public Guid? ReferenceId { get; set; } // WorkOrderId or null for manual
        public string? Remarks { get; set; }
    }
}