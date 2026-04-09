using FactoryMS.Application.DTOs.Schedule;

namespace FactoryMS.Application.Interfaces.Services;

public interface IScheduleService
{
    Task<IEnumerable<ScheduleItemDto>> GetScheduleAsync();
}
