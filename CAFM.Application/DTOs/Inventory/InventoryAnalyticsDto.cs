using System;

namespace CAFM.Application.DTOs.Inventory
{
    public class InventoryAnalyticsDto
    {
        public Guid SparePartId { get; set; }
        public string SparePartName { get; set; } = string.Empty;
        public string PartCode { get; set; } = string.Empty;
        public int TotalConsumed { get; set; }
        public decimal TotalCost { get; set; }
        public int CurrentStock { get; set; }
        public bool IsFastMoving { get; set; }
        public bool IsDeadStock { get; set; }
        public int MonthlyConsumption { get; set; }
        public decimal CostLeakage { get; set; }
    }
}