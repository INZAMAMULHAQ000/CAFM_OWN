using CAFM.Domain.Common;

namespace CAFM.Domain.Entities
{
    public class ComplaintAttachment : BaseEntity
    {
        public Guid ComplaintId { get; set; }
        public Complaint? Complaint { get; set; }
        
        public string FileName { get; set; } = string.Empty;
        public string FileUrl { get; set; } = string.Empty;
    }
}
