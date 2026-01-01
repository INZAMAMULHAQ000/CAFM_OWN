using CAFM.Domain.Common;
using System;

namespace CAFM.Domain.Entities
{
    public class PpmChecklistItem : BaseEntity
    {
        public Guid PpmPlanId { get; set; }
        public PpmPlan? PpmPlan { get; set; }
        
        public string Description { get; set; } = string.Empty;
        public bool IsMandatory { get; set; }
    }
}
