using FactoryMS.Domain.Enums;

namespace FactoryMS.Application.DTOs.CoilOrder;

public class UpdateCoilOrderStatusDto
{
    public CoilOrderStatus Status { get; set; }
    public int? FurnaceId { get; set; }
    public DateTime? EstimatedFreeAt { get; set; }
}
