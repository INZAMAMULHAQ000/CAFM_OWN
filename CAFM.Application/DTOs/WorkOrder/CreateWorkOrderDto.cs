using CAFM.Domain.Entities;
using CAFM.Application.DTOs.WorkOrderTask;

namespace CAFM.Application.DTOs.WorkOrder
{
    public class CreateWorkOrderDto
    {
        public Guid? AssetId { get; set; }
        public Guid LocationId { get; set; }
        public WorkOrderType WorkOrderType { get; set; }
        public Guid PriorityId { get; set; }
        public Guid CreatedByUserId { get; set; }
        public string Description { get; set; } = string.Empty;
        public ICollection<CreateWorkOrderTaskDto>? InitialTasks { get; set; }
    }
}
