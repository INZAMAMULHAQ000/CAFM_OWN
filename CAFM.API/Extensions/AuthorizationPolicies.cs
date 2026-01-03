using Microsoft.AspNetCore.Authorization;

namespace CAFM.API.Extensions
{
    public static class AuthorizationPolicies
    {
        public static void AddAuthorizationPolicies(this IServiceCollection services)
        {
            services.AddAuthorization(options =>
            {
                // SuperAdmin policy - full access
                options.AddPolicy("SuperAdmin", policy =>
                    policy.RequireClaim("Role", "SuperAdmin"));

                // ClientAdmin policy - full access within tenant
                options.AddPolicy("ClientAdmin", policy =>
                    policy.RequireClaim("Role", "ClientAdmin"));

                // FacilityManager policy - Assets, WO, PPM, Vendors, Inventory
                options.AddPolicy("FacilityManager", policy =>
                    policy.RequireClaim("Role", "FacilityManager"));

                // Supervisor policy - Assign & monitor work
                options.AddPolicy("Supervisor", policy =>
                    policy.RequireClaim("Role", "Supervisor"));

                // Technician policy - View & update assigned work orders only
                options.AddPolicy("Technician", policy =>
                    policy.RequireClaim("Role", "Technician"));

                // Viewer policy - Read-only dashboards
                options.AddPolicy("Viewer", policy =>
                    policy.RequireClaim("Role", "Viewer"));

                // Combined policies for specific operations
                options.AddPolicy("CanManageAssets", policy =>
                    policy.RequireClaim("Role", new[] { "SuperAdmin", "ClientAdmin", "FacilityManager" }));

                options.AddPolicy("CanManageWorkOrders", policy =>
                    policy.RequireClaim("Role", new[] { "SuperAdmin", "ClientAdmin", "FacilityManager", "Supervisor" }));

                options.AddPolicy("CanViewWorkOrders", policy =>
                    policy.RequireClaim("Role", new[] { "SuperAdmin", "ClientAdmin", "FacilityManager", "Supervisor", "Technician", "Viewer" }));

                options.AddPolicy("CanUpdateWorkOrders", policy =>
                    policy.RequireClaim("Role", new[] { "SuperAdmin", "ClientAdmin", "FacilityManager", "Supervisor", "Technician" }));

                // Mobile-specific policies
                options.AddPolicy("MobileTechnician", policy =>
                    policy.RequireClaim("Role", "Technician"));

                options.AddPolicy("CanManageUsers", policy =>
                    policy.RequireClaim("Role", new[] { "SuperAdmin", "ClientAdmin" }));

                options.AddPolicy("CanManageVendors", policy =>
                    policy.RequireClaim("Role", new[] { "SuperAdmin", "ClientAdmin", "FacilityManager" }));

                options.AddPolicy("CanManageInventory", policy =>
                    policy.RequireClaim("Role", new[] { "SuperAdmin", "ClientAdmin", "FacilityManager" }));
            });
        }
    }
}