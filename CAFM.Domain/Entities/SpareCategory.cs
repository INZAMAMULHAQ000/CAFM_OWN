using CAFM.Domain.Common;

namespace CAFM.Domain.Entities
{
    public class SpareCategory : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        
        // Navigation properties
        public virtual ICollection<SparePart> SpareParts { get; set; } = new List<SparePart>();
    }
}