using AutoMapper;
using FactoryMS.Application.DTOs.CoilOrder;
using FactoryMS.Application.Interfaces.Repositories;
using FactoryMS.Application.Interfaces.Services;
using FactoryMS.Domain.Entities;
using FactoryMS.Domain.Enums;

namespace FactoryMS.Application.Services;

public class CoilOrderService : BaseService<CoilOrder, ICoilOrderRepository>, ICoilOrderService
{
    private readonly IFurnaceRepository _furnaceRepository;
    private readonly ICompanyRepository _companyRepository;
    private readonly IMapper _mapper;

    public CoilOrderService(
        ICoilOrderRepository repository,
        IFurnaceRepository furnaceRepository,
        ICompanyRepository companyRepository,
        IMapper mapper) : base(repository)
    {
        _furnaceRepository = furnaceRepository;
        _companyRepository = companyRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<CoilOrderResponseDto>> GetAllAsync(CoilOrderStatus? status = null, int? companyId = null)
    {
        IEnumerable<CoilOrder> orders;

        if (status.HasValue)
            orders = await Repository.GetByStatusAsync(status.Value);
        else if (companyId.HasValue)
            orders = await Repository.GetByCompanyAsync(companyId.Value);
        else
            orders = await Repository.GetAllAsync();

        return _mapper.Map<IEnumerable<CoilOrderResponseDto>>(orders);
    }

    public async Task<CoilOrderResponseDto> GetByIdAsync(int id)
    {
        var order = await Repository.GetWithDetailsAsync(id)
            ?? throw new KeyNotFoundException($"Coil order with ID {id} not found.");
        return _mapper.Map<CoilOrderResponseDto>(order);
    }

    public async Task<CoilOrderResponseDto> CreateAsync(CreateCoilOrderDto dto)
    {
        var company = await _companyRepository.GetByIdAsync(dto.CompanyId)
            ?? throw new KeyNotFoundException($"Company with ID {dto.CompanyId} not found.");

        var order = new CoilOrder
        {
            CompanyId = dto.CompanyId,
            Company = company,
            Weight = dto.Weight,
            OrderDate = dto.OrderDate,
            ExpectedDispatchDate = dto.ExpectedDispatchDate,
            Status = CoilOrderStatus.Received
        };

        await Repository.AddAsync(order);
        await Repository.SaveChangesAsync();
        return _mapper.Map<CoilOrderResponseDto>(order);
    }

    public async Task<CoilOrderResponseDto> UpdateAsync(int id, UpdateCoilOrderDto dto)
    {
        var order = await Repository.GetWithDetailsAsync(id)
            ?? throw new KeyNotFoundException($"Coil order with ID {id} not found.");

        if (order.Status == CoilOrderStatus.Dispatched)
            throw new InvalidOperationException("Cannot update a dispatched order.");

        var company = await _companyRepository.GetByIdAsync(dto.CompanyId)
            ?? throw new KeyNotFoundException($"Company with ID {dto.CompanyId} not found.");

        order.CompanyId = dto.CompanyId;
        order.Company = company;
        order.Weight = dto.Weight;
        order.ExpectedDispatchDate = dto.ExpectedDispatchDate;
        order.UpdatedAt = DateTime.UtcNow;

        Repository.Update(order);
        await Repository.SaveChangesAsync();
        return _mapper.Map<CoilOrderResponseDto>(order);
    }

    public async Task<CoilOrderResponseDto> UpdateStatusAsync(int id, UpdateCoilOrderStatusDto dto)
    {
        var order = await Repository.GetWithDetailsAsync(id)
            ?? throw new KeyNotFoundException($"Coil order with ID {id} not found.");

        if (dto.Status == CoilOrderStatus.InProcess)
        {
            if (!dto.FurnaceId.HasValue)
                throw new InvalidOperationException("A furnace must be assigned when moving order to In Process.");

            // Release the old furnace if reassigning to a different one
            if (order.FurnaceId.HasValue && order.FurnaceId != dto.FurnaceId)
            {
                var oldFurnace = await _furnaceRepository.GetByIdAsync(order.FurnaceId.Value);
                if (oldFurnace != null)
                {
                    oldFurnace.Status = FurnaceStatus.Available;
                    oldFurnace.CurrentOrderId = null;
                    oldFurnace.EstimatedFreeAt = null;
                    oldFurnace.UpdatedAt = DateTime.UtcNow;
                    _furnaceRepository.Update(oldFurnace);
                }
            }

            var furnace = await _furnaceRepository.GetByIdAsync(dto.FurnaceId.Value)
                ?? throw new KeyNotFoundException($"Furnace with ID {dto.FurnaceId} not found.");

            if (furnace.Status != FurnaceStatus.Available)
                throw new InvalidOperationException($"Furnace '{furnace.Name}' is not available.");

            furnace.Status = FurnaceStatus.InUse;
            furnace.CurrentOrderId = order.Id;
            furnace.EstimatedFreeAt = dto.EstimatedFreeAt;
            furnace.UpdatedAt = DateTime.UtcNow;
            _furnaceRepository.Update(furnace);

            order.FurnaceId = dto.FurnaceId;
            order.Furnace = furnace;
        }
        else if ((dto.Status == CoilOrderStatus.Dispatched || dto.Status == CoilOrderStatus.Processed || dto.Status == CoilOrderStatus.Received) && order.FurnaceId.HasValue)
        {
            var furnace = await _furnaceRepository.GetByIdAsync(order.FurnaceId.Value);
            if (furnace != null)
            {
                furnace.Status = FurnaceStatus.Available;
                furnace.CurrentOrderId = null;
                furnace.EstimatedFreeAt = null;
                furnace.UpdatedAt = DateTime.UtcNow;
                _furnaceRepository.Update(furnace);
            }
            order.FurnaceId = null;
            order.Furnace = null;
        }

        order.Status = dto.Status;
        order.UpdatedAt = DateTime.UtcNow;

        Repository.Update(order);
        await Repository.SaveChangesAsync();
        return _mapper.Map<CoilOrderResponseDto>(order);
    }

    public async Task DeleteAsync(int id)
    {
        var order = await Repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Coil order with ID {id} not found.");

        if (order.FurnaceId.HasValue)
        {
            var furnace = await _furnaceRepository.GetByIdAsync(order.FurnaceId.Value);
            if (furnace != null)
            {
                furnace.Status = FurnaceStatus.Available;
                furnace.CurrentOrderId = null;
                furnace.EstimatedFreeAt = null;
                furnace.UpdatedAt = DateTime.UtcNow;
                _furnaceRepository.Update(furnace);
            }
        }

        Repository.Delete(order);
        await Repository.SaveChangesAsync();
    }
}
