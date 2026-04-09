namespace FactoryMS.Application.DTOs.CoilOrder;

public class UpdateCoilOrderDto
{
    public int CompanyId { get; set; }
    public decimal Weight { get; set; }
    public DateTime ExpectedDispatchDate { get; set; }
}
