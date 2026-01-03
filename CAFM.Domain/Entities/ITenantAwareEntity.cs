namespace CAFM.Domain.Entities
{
    public interface ITenantAwareEntity
    {
        int TenantId { get; set; }
    }
}