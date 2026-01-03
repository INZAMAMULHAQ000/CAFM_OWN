using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using CAFM.Application.Interfaces;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;

namespace CAFM.Infrastructure.Services
{
    public class CacheService : ICacheService
    {
        private readonly IDistributedCache _distributedCache;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITenantContextService _tenantContextService;
        private readonly ILogger<CacheService> _logger;

        public CacheService(
            IDistributedCache distributedCache, 
            IUnitOfWork unitOfWork,
            ITenantContextService tenantContextService,
            ILogger<CacheService> logger)
        {
            _distributedCache = distributedCache;
            _unitOfWork = unitOfWork;
            _tenantContextService = tenantContextService;
            _logger = logger;
        }

        public async Task<T?> GetAsync<T>(string key)
        {
            try
            {
                var cachedValue = await _distributedCache.GetStringAsync(key);
                if (string.IsNullOrEmpty(cachedValue))
                    return default(T);

                return JsonSerializer.Deserialize<T>(cachedValue);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to get cached value for key: {Key}", key);
                return default(T);
            }
        }

        public async Task SetAsync<T>(string key, T value, TimeSpan? expiration = null)
        {
            try
            {
                var serializedValue = JsonSerializer.Serialize(value);
                var options = new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = expiration ?? TimeSpan.FromHours(1)
                };

                await _distributedCache.SetStringAsync(key, serializedValue, options);

                // Store cache entry metadata for management
                var cacheEntry = new CacheEntry
                {
                    Key = key,
                    Value = serializedValue,
                    DataType = typeof(T).AssemblyQualifiedName ?? typeof(T).Name,
                    ExpirationTime = DateTime.UtcNow.Add(options.AbsoluteExpirationRelativeToNow ?? TimeSpan.FromHours(1)),
                    TenantId = _tenantContextService.TenantId,
                    IsTenantSpecific = _tenantContextService.TenantId.HasValue
                };

                // Try to save cache entry metadata, but don't fail if it doesn't work
                try
                {
                    await _unitOfWork.CacheEntries.AddAsync(cacheEntry);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to save cache entry metadata for key: {Key}", key);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to set cached value for key: {Key}", key);
            }
        }

        public async Task<bool> RemoveAsync(string key)
        {
            try
            {
                await _distributedCache.RemoveAsync(key);
                
                // Remove cache entry metadata
                try
                {
                    var cacheEntry = await _unitOfWork.CacheEntries
                        .GetQueryable()
                        .FirstOrDefaultAsync(ce => ce.Key == key);
                    
                    if (cacheEntry != null)
                    {
                        await _unitOfWork.CacheEntries.DeleteAsync(cacheEntry);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to remove cache entry metadata for key: {Key}", key);
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to remove cached value for key: {Key}", key);
                return false;
            }
        }

        public async Task<bool> ExistsAsync(string key)
        {
            try
            {
                var value = await _distributedCache.GetStringAsync(key);
                return !string.IsNullOrEmpty(value);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to check existence of cached value for key: {Key}", key);
                return false;
            }
        }

        public async Task RemoveByPatternAsync(string pattern)
        {
            try
            {
                // Note: Redis pattern removal requires server-side scripting or direct Redis access
                // For now, we'll remove from our metadata and rely on expiration for the actual cache
                var tenantId = _tenantContextService.TenantId;
                var query = _unitOfWork.CacheEntries.GetQueryable();

                if (tenantId.HasValue)
                {
                    query = query.Where(ce => ce.TenantId == tenantId);
                }

                // For pattern matching, we'll use a simple approach with Contains
                // A more sophisticated approach would use actual Redis pattern matching
                var cacheEntries = await query.ToListAsync();

                foreach (var entry in cacheEntries)
                {
                    if (MatchesPattern(entry.Key, pattern))
                    {
                        await _distributedCache.RemoveAsync(entry.Key);
                        await _unitOfWork.CacheEntries.DeleteAsync(entry);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to remove cached values by pattern: {Pattern}", pattern);
            }
        }

        public async Task RemoveByTagsAsync(params string[] tags)
        {
            try
            {
                var tenantId = _tenantContextService.TenantId;
                var query = _unitOfWork.CacheEntries.GetQueryable();

                if (tenantId.HasValue)
                {
                    query = query.Where(ce => ce.TenantId == tenantId);
                }

                var cacheEntries = await query.ToListAsync();

                foreach (var entry in cacheEntries)
                {
                    if (!string.IsNullOrEmpty(entry.Tags))
                    {
                        var entryTags = entry.Tags.Split(',', StringSplitOptions.RemoveEmptyEntries);
                        if (tags.Any(tag => entryTags.Contains(tag.Trim())))
                        {
                            await _distributedCache.RemoveAsync(entry.Key);
                            await _unitOfWork.CacheEntries.DeleteAsync(entry);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to remove cached values by tags: {Tags}", string.Join(",", tags));
            }
        }

        public async Task RefreshAsync(string key, TimeSpan? expiration = null)
        {
            try
            {
                var currentValue = await GetAsync<object>(key);
                if (currentValue != null)
                {
                    await SetAsync(key, currentValue, expiration);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to refresh cached value for key: {Key}", key);
            }
        }

        private bool MatchesPattern(string key, string pattern)
        {
            // Simple pattern matching - supports * wildcard
            if (string.IsNullOrEmpty(pattern))
                return true;

            if (pattern == "*")
                return true;

            // Convert wildcard pattern to regex
            var regexPattern = "^" + System.Text.RegularExpressions.Regex.Escape(pattern)
                .Replace("\\?", ".")
                .Replace("\\*", ".*") + "$";

            return System.Text.RegularExpressions.Regex.IsMatch(key, regexPattern);
        }
    }
}