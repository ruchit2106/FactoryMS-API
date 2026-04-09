namespace FactoryMS.Application.DTOs.CoilOrder;

public class CoilOrderResponseDto
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public int? FurnaceId { get; set; }
    public string? FurnaceName { get; set; }
    public decimal Weight { get; set; }
    public DateTime OrderDate { get; set; }
    public DateTime ExpectedDispatchDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public bool IsOverdue { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
