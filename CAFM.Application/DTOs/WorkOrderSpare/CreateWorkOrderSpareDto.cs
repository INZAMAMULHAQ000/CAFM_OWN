namespace CAFM.Application.DTOs.WorkOrderSpare
{
    public class CreateWorkOrderSpareDto
    {
        public Guid WorkOrderId { get; set; }
        public Guid SparePartId { get; set; }
        public int QuantityUsed { get; set; }
    }
}