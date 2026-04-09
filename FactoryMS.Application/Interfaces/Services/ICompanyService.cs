using FactoryMS.Application.DTOs.Company;

namespace FactoryMS.Application.Interfaces.Services;

public interface ICompanyService
{
    Task<IEnumerable<CompanyResponseDto>> GetAllAsync();
    Task<CompanyResponseDto> GetByIdAsync(int id);
    Task<CompanyResponseDto> CreateAsync(CreateCompanyDto dto);
    Task<CompanyResponseDto> UpdateAsync(int id, UpdateCompanyDto dto);
    Task DeleteAsync(int id);
}
