namespace FactoryMS.Application.DTOs.CoilOrder;

public class CreateCoilOrderDto
{
    public int CompanyId { get; set; }
    public decimal Weight { get; set; }
    public DateTime OrderDate { get; set; }
    public DateTime ExpectedDispatchDate { get; set; }
}
