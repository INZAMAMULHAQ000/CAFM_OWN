using System;
using CAFM.Domain.Common;

namespace CAFM.Domain.Entities
{
    public class CacheEntry : BaseEntity
    {
        public string Key { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public string DataType { get; set; } = string.Empty; // Type of the cached object
        public DateTime? ExpirationTime { get; set; }
        public int? TenantId { get; set; } // Nullable since some cache entries might be global
        public string? Tags { get; set; } // Comma-separated tags for cache invalidation
        public bool IsTenantSpecific { get; set; } = false;
    }
}