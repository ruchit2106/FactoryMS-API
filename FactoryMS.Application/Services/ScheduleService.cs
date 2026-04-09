using AutoMapper;
using FactoryMS.Application.DTOs.Schedule;
using FactoryMS.Application.Interfaces.Repositories;
using FactoryMS.Application.Interfaces.Services;

namespace FactoryMS.Application.Services;

public class ScheduleService : IScheduleService
{
    private readonly ICoilOrderRepository _coilOrderRepository;
    private readonly IFurnaceRepository _furnaceRepository;
    private readonly IMapper _mapper;

    public ScheduleService(ICoilOrderRepository coilOrderRepository, IFurnaceRepository furnaceRepository, IMapper mapper)
    {
        _coilOrderRepository = coilOrderRepository;
        _furnaceRepository = furnaceRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ScheduleItemDto>> GetScheduleAsync()
    {
        var pendingOrders = (await _coilOrderRepository.GetPendingOrdersForScheduleAsync())
            .OrderBy(o => o.ExpectedDispatchDate)
            .ToList();

        var furnaces = (await _furnaceRepository.GetAvailableFurnacesAsync())
            .OrderBy(f => f.EstimatedFreeAt ?? DateTime.MinValue)
            .ToList();

        var result = new List<ScheduleItemDto>();

        for (int i = 0; i < pendingOrders.Count; i++)
        {
            var order = pendingOrders[i];
            var suggestedFurnace = i < furnaces.Count ? furnaces[i] : null;
            var daysUntilDeadline = (order.ExpectedDispatchDate.Date - DateTime.Today).TotalDays;

            var item = _mapper.Map<ScheduleItemDto>(order);
            item.Priority = i + 1;
            item.IsUrgent = daysUntilDeadline <= 2;
            item.SuggestedFurnaceId = suggestedFurnace?.Id;
            item.SuggestedFurnaceName = suggestedFurnace?.Name;
            item.FurnaceAvailableAt = suggestedFurnace?.EstimatedFreeAt;

            result.Add(item);
        }

        return result;
    }
}
