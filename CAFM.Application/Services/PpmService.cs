using AutoMapper;
using CAFM.Application.DTOs.Ppm;
using CAFM.Application.DTOs.WorkOrder;
using CAFM.Application.DTOs.WorkOrderTask;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CAFM.Application.Services
{
    public class PpmService : IPpmService
    {
        private readonly IPpmPlanRepository _ppmPlanRepository;
        private readonly IPpmScheduleRepository _ppmScheduleRepository;
        private readonly IWorkOrderService _workOrderService;
        private readonly IMapper _mapper;

        public PpmService(
            IPpmPlanRepository ppmPlanRepository,
            IPpmScheduleRepository ppmScheduleRepository,
            IWorkOrderService workOrderService,
            IMapper mapper)
        {
            _ppmPlanRepository = ppmPlanRepository;
            _ppmScheduleRepository = ppmScheduleRepository;
            _workOrderService = workOrderService;
            _mapper = mapper;
        }

        public async Task<PpmPlanResponseDto> CreatePlanAsync(CreatePpmPlanDto dto)
        {
            var plan = _mapper.Map<PpmPlan>(dto);
            // Default active
            plan.IsActive = true;
            await _ppmPlanRepository.AddAsync(plan);
            
            // Generate initial schedules
            await GenerateSchedulesAsync(plan.Id);
            
            return _mapper.Map<PpmPlanResponseDto>(plan);
        }

        public async Task UpdatePlanAsync(UpdatePpmPlanDto dto)
        {
            var plan = await _ppmPlanRepository.GetByIdAsync(dto.Id);
            if (plan == null) throw new KeyNotFoundException("PPM Plan not found");

            _mapper.Map(dto, plan);
            await _ppmPlanRepository.UpdateAsync(plan);
        }

        public async Task DeletePlanAsync(Guid id)
        {
            await _ppmPlanRepository.SoftDeleteAsync(id);
        }

        public async Task<PpmPlanResponseDto?> GetPlanByIdAsync(Guid id)
        {
            var plan = await _ppmPlanRepository.GetPpmPlanWithDetailsAsync(id);
            return _mapper.Map<PpmPlanResponseDto>(plan);
        }

        public async Task<IEnumerable<PpmPlanResponseDto>> GetAllActivePlansAsync()
        {
            var plans = await _ppmPlanRepository.GetActivePlansAsync();
            return _mapper.Map<IEnumerable<PpmPlanResponseDto>>(plans);
        }

        public async Task GenerateSchedulesAsync(Guid ppmPlanId)
        {
            var plan = await _ppmPlanRepository.GetByIdAsync(ppmPlanId);
            if (plan == null) return;

            var generationEndDate = plan.EndDate ?? DateTime.UtcNow.AddYears(1);
            var nextDate = plan.StartDate;
            
            while (nextDate <= generationEndDate)
            {
                // Only generate if we haven't already for this date
                var exists = await _ppmScheduleRepository.ExistsAsync(plan.Id, nextDate);
                if (!exists)
                {
                    var schedule = new PpmSchedule
                    {
                        PpmPlanId = plan.Id,
                        ScheduledDate = nextDate,
                        IsWorkOrderCreated = false
                    };
                    await _ppmScheduleRepository.AddAsync(schedule);
                }

                nextDate = CalculateNextDate(nextDate, plan.FrequencyType, plan.FrequencyInterval);
            }
        }

        private DateTime CalculateNextDate(DateTime currentDate, FrequencyType type, int interval)
        {
            return type switch
            {
                FrequencyType.Daily => currentDate.AddDays(interval),
                FrequencyType.Weekly => currentDate.AddDays(7 * interval),
                FrequencyType.Monthly => currentDate.AddMonths(interval),
                FrequencyType.Quarterly => currentDate.AddMonths(3 * interval),
                FrequencyType.HalfYearly => currentDate.AddMonths(6 * interval),
                FrequencyType.Yearly => currentDate.AddYears(interval),
                _ => currentDate.AddMonths(interval)
            };
        }

        public async Task TriggerWorkOrderAsync(Guid ppmScheduleId)
        {
            var schedule = await _ppmScheduleRepository.GetByIdAsync(ppmScheduleId);
            if (schedule == null) throw new KeyNotFoundException("Schedule not found");
            if (schedule.IsWorkOrderCreated) throw new InvalidOperationException("Work Order already created for this schedule");
            
            var plan = await _ppmPlanRepository.GetPpmPlanWithDetailsAsync(schedule.PpmPlanId);
            if (plan == null) throw new InvalidOperationException("PPM Plan not found for schedule");

            var createWoDto = new CreateWorkOrderDto
            {
                AssetId = plan.AssetId,
                LocationId = plan.Asset?.LocationId ?? Guid.Empty,
                PriorityId = plan.PriorityId,
                WorkOrderType = WorkOrderType.Preventive,
                Description = $"PPM: {plan.MaintenanceName} - {schedule.ScheduledDate:d}",
                CreatedByUserId = Guid.Empty, // System User or Current User
                InitialTasks = plan.ChecklistItems.Select(c => new CreateWorkOrderTaskDto 
                {
                    TaskDescription = c.Description,
                    WorkOrderId = Guid.Empty // Will be ignored/handled by service
                }).ToList()
            };

            var workOrder = await _workOrderService.CreateAsync(createWoDto);
            
            schedule.IsWorkOrderCreated = true;
            schedule.WorkOrderId = workOrder.Id;
            await _ppmScheduleRepository.UpdateAsync(schedule);
        }

        public async Task<IEnumerable<PpmScheduleResponseDto>> GetUpcomingSchedulesAsync(int days)
        {
            var fromDate = DateTime.UtcNow.Date;
            var toDate = fromDate.AddDays(days);
            var schedules = await _ppmScheduleRepository.GetUpcomingSchedulesAsync(fromDate, toDate);
            return _mapper.Map<IEnumerable<PpmScheduleResponseDto>>(schedules);
        }

        public async Task ProcessDueSchedulesAsync()
        {
            var pendingSchedules = await _ppmScheduleRepository.GetPendingSchedulesAsync(DateTime.UtcNow.Date);
            foreach (var schedule in pendingSchedules)
            {
                try 
                {
                    await TriggerWorkOrderAsync(schedule.Id);
                }
                catch (Exception)
                {
                    // Log error and continue with next schedule
                }
            }
        }

        public async Task<PpmComplianceReportDto> GetComplianceReportAsync()
        {
            var allSchedules = await _ppmScheduleRepository.GetAllSchedulesWithWorkOrdersAsync();
            
            var total = allSchedules.Count();
            if (total == 0) 
            {
                return new PpmComplianceReportDto();
            }

            var completed = allSchedules.Count(s => 
                s.IsWorkOrderCreated && 
                s.WorkOrder != null && 
                s.WorkOrder.Status != null && 
                (s.WorkOrder.Status.Name.Equals("Closed", StringComparison.OrdinalIgnoreCase) || 
                 s.WorkOrder.Status.Name.Equals("Completed", StringComparison.OrdinalIgnoreCase)));

            // Pending: Work Order Created but not closed OR Work Order Not Created (but maybe due)
            // Or simpler: Total - Completed
            var pending = total - completed;

            return new PpmComplianceReportDto
            {
                TotalSchedules = total,
                CompletedSchedules = completed,
                PendingSchedules = pending,
                CompliancePercentage = (double)completed / total * 100
            };
        }
    }
}
