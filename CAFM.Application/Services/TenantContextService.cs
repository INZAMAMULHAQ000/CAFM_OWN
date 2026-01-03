using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;

namespace CAFM.Application.Services
{
    public class TenantContextService : ITenantContextService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TenantContextService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public int? TenantId
        {
            get
            {
                var tenantIdClaim = _httpContextAccessor?.HttpContext?.User?.FindFirst("TenantId")?.Value;
                return int.TryParse(tenantIdClaim, out var tenantId) ? tenantId : (int?)null;
            }
        }

        public string? UserId
        {
            get
            {
                var userIdClaim = _httpContextAccessor?.HttpContext?.User?.FindFirst("UserId")?.Value;
                return userIdClaim;
            }
        }

        public string? UserRole
        {
            get
            {
                var roleClaim = _httpContextAccessor?.HttpContext?.User?.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
                return roleClaim;
            }
        }

        public string? UserEmail
        {
            get
            {
                var emailClaim = _httpContextAccessor?.HttpContext?.User?.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
                return emailClaim;
            }
        }

        public bool IsSuperAdmin => UserRole == "SuperAdmin";

        public void SetTenantId(int tenantId)
        {
            // This method is for setting tenant in scenarios where it's not coming from JWT
            // For JWT-based auth, tenant is read from the token claims
        }

        public void SetUserId(string userId)
        {
            // This method is for setting user ID in scenarios where it's not coming from JWT
            // For JWT-based auth, user ID is read from the token claims
        }

        public async Task<bool> ValidateAccessToTenantAsync(int targetTenantId)
        {
            // Super admins can access any tenant
            if (IsSuperAdmin)
                return await Task.FromResult(true);

            // Regular users can only access their own tenant
            return TenantId.HasValue && TenantId.Value == targetTenantId;
        }
    }
}