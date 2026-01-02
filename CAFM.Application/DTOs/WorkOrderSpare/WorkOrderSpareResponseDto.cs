namespace CAFM.Application.DTOs.WorkOrderSpare
{
    public class WorkOrderSpareResponseDto
    {
        public Guid Id { get; set; }
        public Guid WorkOrderId { get; set; }
        public string WorkOrderNumber { get; set; } = string.Empty;
        public Guid SparePartId { get; set; }
        public string SparePartName { get; set; } = string.Empty;
        public string SparePartCode { get; set; } = string.Empty;
        public string SpareCategoryName { get; set; } = string.Empty;
        public int QuantityUsed { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}