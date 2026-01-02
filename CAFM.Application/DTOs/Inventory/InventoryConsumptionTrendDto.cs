using System;

namespace CAFM.Application.DTOs.Inventory
{
    public class InventoryConsumptionTrendDto
    {
        public string Period { get; set; } = string.Empty;
        public DateTime PeriodStart { get; set; }
        public int TotalItemsConsumed { get; set; }
        public decimal TotalCost { get; set; }
        public int SparePartCount { get; set; }
    }
}