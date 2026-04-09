using FactoryMS.Application.DTOs.Dashboard;
using FactoryMS.Application.Interfaces.Services;
using FactoryMS.Domain.Enums;
using FactoryMS.Application.Interfaces.Repositories;
using Microsoft.Extensions.Configuration;

namespace FactoryMS.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly ICoilOrderRepository _coilOrderRepository;
    private readonly IConfiguration _configuration;

    public DashboardService(
        IEmployeeRepository employeeRepository,
        ICoilOrderRepository coilOrderRepository,
        IConfiguration configuration)
    {
        _employeeRepository = employeeRepository;
        _coilOrderRepository = coilOrderRepository;
        _configuration = configuration;
    }

    public async Task<DashboardResponseDto> GetDashboardAsync()
    {
        var activeEmployees = await _employeeRepository.GetActiveEmployeesAsync();
        var inProcessOrders = await _coilOrderRepository.GetByStatusAsync(CoilOrderStatus.InProcess);
        var dispatchedToday = await _coilOrderRepository.GetDispatchedTodayAsync();
        var overdueOrders = await _coilOrderRepository.GetOverdueOrdersAsync();

        var workingDays = int.Parse(_configuration["SalarySettings:WorkingDaysPerMonth"]!);
        var employees = activeEmployees.ToList();

        var totalPayroll = employees.Sum(e =>
        {
            var dailyRate = e.CurrentSalary / workingDays;
            var deduction = dailyRate * e.AbsentDays;
            var overtime = e.OvertimeRatePerHour * e.OvertimeHours;
            return e.CurrentSalary - deduction + overtime;
        });

        return new DashboardResponseDto
        {
            ActiveEmployees = employees.Count,
            OrdersInProcess = inProcessOrders.Count(),
            DispatchedToday = dispatchedToday.Count(),
            OverdueOrders = overdueOrders.Count(),
            TotalMonthlyPayroll = Math.Round(totalPayroll, 2)
        };
    }
}
