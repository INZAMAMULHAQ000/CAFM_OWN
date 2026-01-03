using System;
using System.Linq;
using System.Threading.Tasks;
using CAFM.Application.Interfaces;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using Hangfire;
using Microsoft.EntityFrameworkCore;

namespace CAFM.Infrastructure.Services
{
    public class BackgroundJobService : IBackgroundJobService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITenantContextService _tenantContextService;

        public BackgroundJobService(IUnitOfWork unitOfWork, ITenantContextService tenantContextService)
        {
            _unitOfWork = unitOfWork;
            _tenantContextService = tenantContextService;
        }

        public async Task<string> EnqueueAsync<T>(string jobName, string jobType, Func<Task> job, int? tenantId = null)
        {
            var resolvedTenantId = tenantId ?? _tenantContextService.TenantId ?? 0;
            
            var jobId = BackgroundJob.Enqueue(() => job());

            // Record the job in our database
            var backgroundJob = new BackgroundJob
            {
                JobName = jobName,
                JobType = jobType,
                TenantId = resolvedTenantId,
                IsEnabled = true,
                CronExpression = string.Empty // Not a recurring job
            };

            await _unitOfWork.BackgroundJobs.AddAsync(backgroundJob);

            return jobId;
        }

        public async Task<string> ScheduleAsync<T>(string jobName, string jobType, Func<Task> job, TimeSpan delay, int? tenantId = null)
        {
            var resolvedTenantId = tenantId ?? _tenantContextService.TenantId ?? 0;
            
            var jobId = BackgroundJob.Schedule(() => job(), delay);

            // Record the job in our database
            var backgroundJob = new BackgroundJob
            {
                JobName = jobName,
                JobType = jobType,
                TenantId = resolvedTenantId,
                IsEnabled = true,
                NextRunAt = DateTime.UtcNow.Add(delay),
                CronExpression = string.Empty // Not a recurring job
            };

            await _unitOfWork.BackgroundJobs.AddAsync(backgroundJob);

            return jobId;
        }

        public async Task<string> ScheduleRecurringAsync(string jobName, string jobType, string cronExpression, Func<Task> job, int? tenantId = null)
        {
            var resolvedTenantId = tenantId ?? _tenantContextService.TenantId ?? 0;
            
            RecurringJob.AddOrUpdate(jobName, () => job(), cronExpression);

            // Record or update the job in our database
            var existingJob = await _unitOfWork.BackgroundJobs
                .GetQueryable()
                .Where(j => j.JobName == jobName && j.TenantId == resolvedTenantId)
                .FirstOrDefaultAsync();

            if (existingJob != null)
            {
                existingJob.JobType = jobType;
                existingJob.CronExpression = cronExpression;
                existingJob.IsEnabled = true;
                existingJob.UpdatedAt = DateTime.UtcNow;
                
                await _unitOfWork.BackgroundJobs.UpdateAsync(existingJob);
            }
            else
            {
                var backgroundJob = new BackgroundJob
                {
                    JobName = jobName,
                    JobType = jobType,
                    TenantId = resolvedTenantId,
                    CronExpression = cronExpression,
                    IsEnabled = true
                };

                await _unitOfWork.BackgroundJobs.AddAsync(backgroundJob);
            }

            return jobName;
        }

        public async Task<bool> DeleteRecurringJobAsync(string jobName)
        {
            try
            {
                RecurringJob.RemoveIfExists(jobName);

                // Mark the job as disabled in our database
                var job = await _unitOfWork.BackgroundJobs
                    .GetQueryable()
                    .Where(j => j.JobName == jobName)
                    .FirstOrDefaultAsync();

                if (job != null)
                {
                    job.IsEnabled = false;
                    job.UpdatedAt = DateTime.UtcNow;
                    await _unitOfWork.BackgroundJobs.UpdateAsync(job);
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateJobAsync(string jobName, string cronExpression, int? tenantId = null)
        {
            var resolvedTenantId = tenantId ?? _tenantContextService.TenantId ?? 0;
            
            try
            {
                // Update the recurring job
                RecurringJob.AddOrUpdate(jobName, () => { }, cronExpression);

                // Update the job in our database
                var job = await _unitOfWork.BackgroundJobs
                    .GetQueryable()
                    .Where(j => j.JobName == jobName && j.TenantId == resolvedTenantId)
                    .FirstOrDefaultAsync();

                if (job != null)
                {
                    job.CronExpression = cronExpression;
                    job.UpdatedAt = DateTime.UtcNow;
                    await _unitOfWork.BackgroundJobs.UpdateAsync(job);
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<BackgroundJob?> GetJobAsync(string jobName, int? tenantId = null)
        {
            var resolvedTenantId = tenantId ?? _tenantContextService.TenantId ?? 0;
            
            return await _unitOfWork.BackgroundJobs
                .GetQueryable()
                .Where(j => j.JobName == jobName && j.TenantId == resolvedTenantId)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> EnableJobAsync(string jobName, int? tenantId = null)
        {
            var resolvedTenantId = tenantId ?? _tenantContextService.TenantId ?? 0;
            
            var job = await _unitOfWork.BackgroundJobs
                .GetQueryable()
                .Where(j => j.JobName == jobName && j.TenantId == resolvedTenantId)
                .FirstOrDefaultAsync();

            if (job != null)
            {
                job.IsEnabled = true;
                job.UpdatedAt = DateTime.UtcNow;
                await _unitOfWork.BackgroundJobs.UpdateAsync(job);
                
                // If it's a recurring job, re-enable it in Hangfire
                if (!string.IsNullOrEmpty(job.CronExpression))
                {
                    RecurringJob.AddOrUpdate(jobName, () => { }, job.CronExpression);
                }
                
                return true;
            }

            return false;
        }

        public async Task<bool> DisableJobAsync(string jobName, int? tenantId = null)
        {
            var resolvedTenantId = tenantId ?? _tenantContextService.TenantId ?? 0;
            
            var job = await _unitOfWork.BackgroundJobs
                .GetQueryable()
                .Where(j => j.JobName == jobName && j.TenantId == resolvedTenantId)
                .FirstOrDefaultAsync();

            if (job != null)
            {
                job.IsEnabled = false;
                job.UpdatedAt = DateTime.UtcNow;
                await _unitOfWork.BackgroundJobs.UpdateAsync(job);
                
                // Remove from Hangfire if it's a recurring job
                if (!string.IsNullOrEmpty(job.CronExpression))
                {
                    RecurringJob.RemoveIfExists(jobName);
                }
                
                return true;
            }

            return false;
        }
    }
}