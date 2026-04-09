using AutoMapper;
using FactoryMS.Application.DTOs.Company;
using FactoryMS.Application.Interfaces.Repositories;
using FactoryMS.Application.Interfaces.Services;
using FactoryMS.Domain.Entities;

namespace FactoryMS.Application.Services;

public class CompanyService : BaseService<Company, ICompanyRepository>, ICompanyService
{
    private readonly IMapper _mapper;

    public CompanyService(ICompanyRepository repository, IMapper mapper) : base(repository)
    {
        _mapper = mapper;
    }

    public async Task<IEnumerable<CompanyResponseDto>> GetAllAsync()
    {
        var companies = await Repository.GetAllAsync();
        return _mapper.Map<IEnumerable<CompanyResponseDto>>(companies);
    }

    public async Task<CompanyResponseDto> GetByIdAsync(int id)
    {
        var company = await Repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Company with ID {id} not found.");
        return _mapper.Map<CompanyResponseDto>(company);
    }

    public async Task<CompanyResponseDto> CreateAsync(CreateCompanyDto dto)
    {
        if (await Repository.ExistsByNameAsync(dto.Name))
            throw new InvalidOperationException($"A company named '{dto.Name}' already exists.");

        var company = new Company
        {
            Name = dto.Name,
            ContactPerson = dto.ContactPerson,
            Phone = dto.Phone,
            Email = dto.Email,
            City = dto.City
        };

        await Repository.AddAsync(company);
        await Repository.SaveChangesAsync();
        return _mapper.Map<CompanyResponseDto>(company);
    }

    public async Task<CompanyResponseDto> UpdateAsync(int id, UpdateCompanyDto dto)
    {
        var company = await Repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Company with ID {id} not found.");

        company.Name = dto.Name;
        company.ContactPerson = dto.ContactPerson;
        company.Phone = dto.Phone;
        company.Email = dto.Email;
        company.City = dto.City;
        company.UpdatedAt = DateTime.UtcNow;

        Repository.Update(company);
        await Repository.SaveChangesAsync();
        return _mapper.Map<CompanyResponseDto>(company);
    }

    public async Task DeleteAsync(int id)
    {
        var company = await Repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Company with ID {id} not found.");
        Repository.Delete(company);
        await Repository.SaveChangesAsync();
    }
}
