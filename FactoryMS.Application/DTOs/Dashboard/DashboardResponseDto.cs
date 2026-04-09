namespace FactoryMS.Application.DTOs.Dashboard;

public class DashboardResponseDto
{
    public int ActiveEmployees { get; set; }
    public int OrdersInProcess { get; set; }
    public int DispatchedToday { get; set; }
    public int OverdueOrders { get; set; }
    public decimal TotalMonthlyPayroll { get; set; }
}
