using FactoryMS.Domain.Enums;

namespace FactoryMS.Domain.Entities;

public class CoilOrder : BaseEntity
{
    public int CompanyId { get; set; }
    public Company Company { get; set; } = null!;

    public int? FurnaceId { get; set; }
    public Furnace? Furnace { get; set; }

    public decimal Weight { get; set; }
    public DateTime OrderDate { get; set; }
    public DateTime ExpectedDispatchDate { get; set; }
    public CoilOrderStatus Status { get; set; } = CoilOrderStatus.Received;
}
