namespace FactoryMS.Application.DTOs.Schedule;

public class ScheduleItemDto
{
    public int Priority { get; set; }
    public int OrderId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public decimal Weight { get; set; }
    public DateTime ExpectedDispatchDate { get; set; }
    public bool IsUrgent { get; set; }
    public int? SuggestedFurnaceId { get; set; }
    public string? SuggestedFurnaceName { get; set; }
    public DateTime? FurnaceAvailableAt { get; set; }
}
