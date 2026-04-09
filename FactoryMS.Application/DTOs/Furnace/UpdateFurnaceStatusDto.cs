using FactoryMS.Domain.Enums;

namespace FactoryMS.Application.DTOs.Furnace;

public class UpdateFurnaceStatusDto
{
    public FurnaceStatus Status { get; set; }
    public DateTime? EstimatedFreeAt { get; set; }
}
