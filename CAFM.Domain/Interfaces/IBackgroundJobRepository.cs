using CAFM.Domain.Entities;

namespace CAFM.Domain.Interfaces
{
    public interface IBackgroundJobRepository : IRepository<BackgroundJob>
    {
        // Additional methods specific to BackgroundJob can be added here if needed
    }
}