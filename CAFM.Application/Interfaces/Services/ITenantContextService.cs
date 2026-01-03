namespace CAFM.Application.Interfaces.Services
{
    public interface ITenantContextService
    {
        int? TenantId { get; }
        string? UserId { get; }
        string? UserRole { get; }
        string? UserEmail { get; }
        bool IsSuperAdmin { get; }
        void SetTenantId(int tenantId);
        void SetUserId(string userId);
        Task<bool> ValidateAccessToTenantAsync(int targetTenantId);
    }
}