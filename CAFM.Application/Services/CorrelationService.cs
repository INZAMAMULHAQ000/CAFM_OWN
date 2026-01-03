using System;
using CAFM.Application.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace CAFM.Application.Services
{
    public class CorrelationService : ICorrelationService
    {
        private const string CorrelationIdKey = "CorrelationId";
        private readonly ILogger<CorrelationService> _logger;
        private readonly AsyncLocal<string> _correlationId = new AsyncLocal<string>();

        public CorrelationService(ILogger<CorrelationService> logger)
        {
            _logger = logger;
        }

        public string GetCorrelationId()
        {
            return _correlationId.Value ?? string.Empty;
        }

        public void SetCorrelationId(string correlationId)
        {
            _correlationId.Value = correlationId;
        }

        public string GenerateCorrelationId()
        {
            var correlationId = Guid.NewGuid().ToString();
            _correlationId.Value = correlationId;
            return correlationId;
        }
    }
}