using System.Threading.Tasks;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace CAFM.API.Middleware
{
    public class CorrelationIdMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ICorrelationService _correlationService;
        private readonly ILogger<CorrelationIdMiddleware> _logger;

        public CorrelationIdMiddleware(RequestDelegate next, ICorrelationService correlationService, ILogger<CorrelationIdMiddleware> logger)
        {
            _next = next;
            _correlationService = correlationService;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Get correlation ID from header or generate a new one
            var correlationId = context.Request.Headers["X-Correlation-ID"].ToString();
            if (string.IsNullOrEmpty(correlationId))
            {
                correlationId = _correlationService.GenerateCorrelationId();
            }
            else
            {
                _correlationService.SetCorrelationId(correlationId);
            }

            // Add correlation ID to response headers
            context.Response.Headers["X-Correlation-ID"] = correlationId;

            // Add correlation ID to logging scope
            using (_logger.BeginScope(new { CorrelationId = correlationId }))
            {
                await _next(context);
            }
        }
    }
}