using CAFM.Domain.Common;

namespace CAFM.Domain.Entities
{
    public class ComplaintComment : BaseEntity
    {
        public Guid ComplaintId { get; set; }
        public Complaint? Complaint { get; set; }
        
        public string Comment { get; set; } = string.Empty;
        public Guid CreatedByUserId { get; set; }
    }
}
