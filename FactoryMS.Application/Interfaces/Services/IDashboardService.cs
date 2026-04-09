using FactoryMS.Application.DTOs.Dashboard;

namespace FactoryMS.Application.Interfaces.Services;

public interface IDashboardService
{
    Task<DashboardResponseDto> GetDashboardAsync();
}
