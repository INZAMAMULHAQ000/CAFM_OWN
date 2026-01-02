using CAFM.Domain.Entities;

namespace CAFM.Application.DTOs.InventoryTransaction
{
    public class InventoryTransactionResponseDto
    {
        public Guid Id { get; set; }
        public Guid SparePartId { get; set; }
        public string SparePartName { get; set; } = string.Empty;
        public string SparePartCode { get; set; } = string.Empty;
        public string SpareCategoryName { get; set; } = string.Empty;
        public Guid InventoryStockId { get; set; }
        public int TransactionType { get; set; } // Using int to represent TransactionType enum
        public string TransactionTypeName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public int ReferenceType { get; set; } // Using int to represent ReferenceType enum
        public string ReferenceTypeName { get; set; } = string.Empty;
        public Guid? ReferenceId { get; set; } // WorkOrderId or null for manual
        public string? Remarks { get; set; }
        public DateTime TransactionDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}