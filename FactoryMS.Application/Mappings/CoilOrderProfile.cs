using AutoMapper;
using FactoryMS.Application.DTOs.CoilOrder;
using FactoryMS.Domain.Entities;
using FactoryMS.Domain.Enums;

namespace FactoryMS.Application.Mappings;

public class CoilOrderProfile : Profile
{
    public CoilOrderProfile()
    {
        CreateMap<CoilOrder, CoilOrderResponseDto>()
            .ForMember(dest => dest.CompanyName,
                opt => opt.MapFrom(src => src.Company != null ? src.Company.Name : string.Empty))
            .ForMember(dest => dest.FurnaceName,
                opt => opt.MapFrom(src => src.Furnace != null ? src.Furnace.Name : null))
            .ForMember(dest => dest.Status,
                opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.IsOverdue,
                opt => opt.MapFrom(src =>
                    src.Status != CoilOrderStatus.Dispatched &&
                    src.ExpectedDispatchDate.Date < DateTime.Today));
    }
}
