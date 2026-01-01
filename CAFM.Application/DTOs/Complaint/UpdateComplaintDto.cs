using CAFM.Domain.Entities;

namespace CAFM.Application.DTOs.Complaint
{
    public class UpdateComplaintDto
    {
        public Guid Id { get; set; }
        public string RequesterName { get; set; } = string.Empty;
        public string RequesterContact { get; set; } = string.Empty;
        public string? RequesterEmail { get; set; }
        public Guid LocationId { get; set; }
        public Guid? AssetId { get; set; }
        public ComplaintCategory Category { get; set; }
        public string Description { get; set; } = string.Empty;
        public Guid PriorityId { get; set; }
        public Guid StatusId { get; set; }
    }
}
