namespace FactoryMS.Application.DTOs.Furnace;

public class FurnaceResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime? EstimatedFreeAt { get; set; }
    public string? CurrentOrderCompany { get; set; }
    public int? CurrentOrderId { get; set; }
}
