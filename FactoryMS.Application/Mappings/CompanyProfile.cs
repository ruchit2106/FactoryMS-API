using AutoMapper;
using FactoryMS.Application.DTOs.Company;
using FactoryMS.Domain.Entities;

namespace FactoryMS.Application.Mappings;

public class CompanyProfile : Profile
{
    public CompanyProfile()
    {
        CreateMap<Company, CompanyResponseDto>()
            .ForMember(dest => dest.TotalOrders,
                opt => opt.MapFrom(src => src.CoilOrders != null ? src.CoilOrders.Count : 0));
    }
}
