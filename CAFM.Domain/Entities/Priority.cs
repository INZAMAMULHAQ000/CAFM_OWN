using CAFM.Domain.Common;

namespace CAFM.Domain.Entities
{
    public class Priority : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public int ResponseTimeMinutes { get; set; }
        public int ResolutionTimeMinutes { get; set; }
    }
}
