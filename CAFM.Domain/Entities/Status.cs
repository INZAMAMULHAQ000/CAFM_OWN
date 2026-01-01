using CAFM.Domain.Common;

namespace CAFM.Domain.Entities
{
    public class Status : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public bool IsClosedState { get; set; }
    }
}
