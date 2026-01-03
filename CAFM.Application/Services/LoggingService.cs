using System;
using System.Collections.Generic;
using CAFM.Application.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace CAFM.Application.Services
{
    public class LoggingService : ILoggingService
    {
        private readonly ILogger<LoggingService> _logger;
        private readonly ICorrelationService _correlationService;

        public LoggingService(ILogger<LoggingService> logger, ICorrelationService correlationService)
        {
            _logger = logger;
            _correlationService = correlationService;
        }

        public void LogTrace(string message, IDictionary<string, object>? properties = null)
        {
            var logProperties = AddCorrelationId(properties);
            using var scope = _logger.BeginScope(logProperties);
            _logger.LogTrace(message);
        }

        public void LogDebug(string message, IDictionary<string, object>? properties = null)
        {
            var logProperties = AddCorrelationId(properties);
            using var scope = _logger.BeginScope(logProperties);
            _logger.LogDebug(message);
        }

        public void LogInformation(string message, IDictionary<string, object>? properties = null)
        {
            var logProperties = AddCorrelationId(properties);
            using var scope = _logger.BeginScope(logProperties);
            _logger.LogInformation(message);
        }

        public void LogWarning(string message, IDictionary<string, object>? properties = null)
        {
            var logProperties = AddCorrelationId(properties);
            using var scope = _logger.BeginScope(logProperties);
            _logger.LogWarning(message);
        }

        public void LogError(Exception? exception, string message, IDictionary<string, object>? properties = null)
        {
            var logProperties = AddCorrelationId(properties);
            using var scope = _logger.BeginScope(logProperties);
            _logger.LogError(exception, message);
        }

        public void LogCritical(Exception? exception, string message, IDictionary<string, object>? properties = null)
        {
            var logProperties = AddCorrelationId(properties);
            using var scope = _logger.BeginScope(logProperties);
            _logger.LogCritical(exception, message);
        }

        private IDictionary<string, object> AddCorrelationId(IDictionary<string, object>? properties)
        {
            var result = properties != null ? new Dictionary<string, object>(properties) : new Dictionary<string, object>();
            result["CorrelationId"] = _correlationService.GetCorrelationId();
            return result;
        }
    }
}