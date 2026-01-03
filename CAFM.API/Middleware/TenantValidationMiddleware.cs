using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;

namespace CAFM.API.Middleware
{
    public class TenantValidationMiddleware
    {
        private readonly RequestDelegate _next;

        public TenantValidationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, ITenantContextService tenantContextService)
        {
            // Skip tenant validation for auth endpoints
            if (context.Request.Path.StartsWithSegments("/api/auth"))
            {
                await _next(context);
                return;
            }

            // Skip for SuperAdmin
            if (tenantContextService.IsSuperAdmin)
            {
                await _next(context);
                return;
            }

            // Validate tenant access
            if (!tenantContextService.TenantId.HasValue)
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Unauthorized: No tenant information found in token");
                return;
            }

            await _next(context);
        }
    }
}