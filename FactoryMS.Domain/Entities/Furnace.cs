using FactoryMS.Domain.Enums;

namespace FactoryMS.Domain.Entities;

public class Furnace : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public FurnaceStatus Status { get; set; } = FurnaceStatus.Available;
    public DateTime? EstimatedFreeAt { get; set; }

    public int? CurrentOrderId { get; set; }
    public CoilOrder? CurrentOrder { get; set; }
}
