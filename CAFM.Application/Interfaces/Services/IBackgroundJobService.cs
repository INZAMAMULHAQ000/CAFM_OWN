using System;
using System.Threading.Tasks;
using CAFM.Domain.Entities;

namespace CAFM.Application.Interfaces.Services
{
    public interface IBackgroundJobService
    {
        Task<string> EnqueueAsync<T>(string jobName, string jobType, Func<Task> job, int? tenantId = null);
        Task<string> ScheduleAsync<T>(string jobName, string jobType, Func<Task> job, TimeSpan delay, int? tenantId = null);
        Task<string> ScheduleRecurringAsync(string jobName, string jobType, string cronExpression, Func<Task> job, int? tenantId = null);
        Task<bool> DeleteRecurringJobAsync(string jobName);
        Task<bool> UpdateJobAsync(string jobName, string cronExpression, int? tenantId = null);
        Task<BackgroundJob?> GetJobAsync(string jobName, int? tenantId = null);
        Task<bool> EnableJobAsync(string jobName, int? tenantId = null);
        Task<bool> DisableJobAsync(string jobName, int? tenantId = null);
    }
}