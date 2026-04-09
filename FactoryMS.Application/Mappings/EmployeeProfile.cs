using AutoMapper;
using FactoryMS.Application.DTOs.Employee;
using FactoryMS.Domain.Entities;

namespace FactoryMS.Application.Mappings;

public class EmployeeProfile : Profile
{
    public EmployeeProfile()
    {
        CreateMap<Employee, EmployeeResponseDto>()
            .ForMember(dest => dest.Shift,  opt => opt.MapFrom(src => src.Shift.ToString()))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.DailyRate,        opt => opt.Ignore())
            .ForMember(dest => dest.AbsentDeduction,  opt => opt.Ignore())
            .ForMember(dest => dest.OvertimePay,      opt => opt.Ignore())
            .ForMember(dest => dest.MonthlyPayable,   opt => opt.Ignore());
    }
}
