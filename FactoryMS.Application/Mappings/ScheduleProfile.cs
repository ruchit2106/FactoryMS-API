using AutoMapper;
using FactoryMS.Application.DTOs.Schedule;
using FactoryMS.Domain.Entities;

namespace FactoryMS.Application.Mappings;

public class ScheduleProfile : Profile
{
    public ScheduleProfile()
    {
        CreateMap<CoilOrder, ScheduleItemDto>()
            .ForMember(dest => dest.OrderId,
                opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.CompanyName,
                opt => opt.MapFrom(src => src.Company != null ? src.Company.Name : string.Empty))
            .ForMember(dest => dest.Priority,
                opt => opt.Ignore())
            .ForMember(dest => dest.IsUrgent,
                opt => opt.Ignore())
            .ForMember(dest => dest.SuggestedFurnaceId,
                opt => opt.Ignore())
            .ForMember(dest => dest.SuggestedFurnaceName,
                opt => opt.Ignore())
            .ForMember(dest => dest.FurnaceAvailableAt,
                opt => opt.Ignore());
    }
}
