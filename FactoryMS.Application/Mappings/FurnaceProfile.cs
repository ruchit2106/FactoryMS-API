using AutoMapper;
using FactoryMS.Application.DTOs.Furnace;
using FactoryMS.Domain.Entities;

namespace FactoryMS.Application.Mappings;

public class FurnaceProfile : Profile
{
    public FurnaceProfile()
    {
        CreateMap<Furnace, FurnaceResponseDto>()
            .ForMember(dest => dest.Status,
                opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.CurrentOrderCompany,
                opt => opt.MapFrom(src => src.CurrentOrder != null ? src.CurrentOrder.Company.Name : null));
    }
}
