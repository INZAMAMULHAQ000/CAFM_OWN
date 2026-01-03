using System;
using CAFM.Domain.Common;

namespace CAFM.Domain.Entities
{
    public class TenantPlan : BaseEntity, ITenantAwareEntity
    {
        public int TenantId { get; set; }
        public string PlanName { get; set; } = string.Empty;
        public string PlanCode { get; set; } = string.Empty; // Unique identifier for the plan
        public string Description { get; set; } = string.Empty;
        public decimal MonthlyPrice { get; set; }
        public decimal AnnualPrice { get; set; }
        
        // Limits
        public int MaxAssets { get; set; } = -1; // -1 means unlimited
        public int MaxUsers { get; set; } = -1;  // -1 means unlimited
        public int MaxWorkOrders { get; set; } = -1; // -1 means unlimited
        public int MaxVendors { get; set; } = -1; // -1 means unlimited
        public int MaxLocations { get; set; } = -1; // -1 means unlimited
        
        // Feature flags for the plan
        public bool IsPredictiveMaintenanceEnabled { get; set; } = false;
        public bool IsMobileApiEnabled { get; set; } = false;
        public bool IsVendorAnalyticsEnabled { get; set; } = false;
        public bool IsAdvancedReportingEnabled { get; set; } = false;
        
        // Status
        public bool IsActive { get; set; } = true;
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? NextBillingDate { get; set; }
        
        // Usage tracking (for soft enforcement)
        public int CurrentAssetCount { get; set; } = 0;
        public int CurrentUserCount { get; set; } = 0;
        public int CurrentWorkOrderCount { get; set; } = 0;
    }
}