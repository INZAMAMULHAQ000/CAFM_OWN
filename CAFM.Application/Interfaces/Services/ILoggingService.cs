using System;
using System.Collections.Generic;

namespace CAFM.Application.Interfaces.Services
{
    public interface ILoggingService
    {
        void LogTrace(string message, IDictionary<string, object>? properties = null);
        void LogDebug(string message, IDictionary<string, object>? properties = null);
        void LogInformation(string message, IDictionary<string, object>? properties = null);
        void LogWarning(string message, IDictionary<string, object>? properties = null);
        void LogError(Exception? exception, string message, IDictionary<string, object>? properties = null);
        void LogCritical(Exception? exception, string message, IDictionary<string, object>? properties = null);
    }
}