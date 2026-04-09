using FactoryMS.Application.DTOs.CoilOrder;
using FactoryMS.Domain.Enums;

namespace FactoryMS.Application.Interfaces.Services;

public interface ICoilOrderService
{
    Task<IEnumerable<CoilOrderResponseDto>> GetAllAsync(CoilOrderStatus? status = null, int? companyId = null);
    Task<CoilOrderResponseDto> GetByIdAsync(int id);
    Task<CoilOrderResponseDto> CreateAsync(CreateCoilOrderDto dto);
    Task<CoilOrderResponseDto> UpdateAsync(int id, UpdateCoilOrderDto dto);
    Task<CoilOrderResponseDto> UpdateStatusAsync(int id, UpdateCoilOrderStatusDto dto);
    Task DeleteAsync(int id);
}
