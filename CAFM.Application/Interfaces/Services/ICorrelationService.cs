using System;

namespace CAFM.Application.Interfaces.Services
{
    public interface ICorrelationService
    {
        string GetCorrelationId();
        void SetCorrelationId(string correlationId);
        string GenerateCorrelationId();
    }
}