using FactoryMS.Application.DTOs.Furnace;

namespace FactoryMS.Application.Interfaces.Services;

public interface IFurnaceService
{
    Task<IEnumerable<FurnaceResponseDto>> GetAllAsync();
    Task<IEnumerable<FurnaceResponseDto>> GetAvailableAsync();
    Task<FurnaceResponseDto> GetByIdAsync(int id);
    Task<FurnaceResponseDto> CreateAsync(CreateFurnaceDto dto);
    Task<FurnaceResponseDto> UpdateStatusAsync(int id, UpdateFurnaceStatusDto dto);
    Task DeleteAsync(int id);
}
