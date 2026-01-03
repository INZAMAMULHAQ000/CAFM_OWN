using CAFM.Domain.Entities;

namespace CAFM.Domain.Interfaces
{
    public interface IAuditLogRepository : IRepository<AuditLog>
    {
        // Additional methods specific to AuditLog can be added here if needed
    }
}