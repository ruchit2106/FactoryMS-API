using AutoMapper;
using FactoryMS.Application.DTOs.Furnace;
using FactoryMS.Application.Interfaces.Repositories;
using FactoryMS.Application.Interfaces.Services;
using FactoryMS.Domain.Entities;
using FactoryMS.Domain.Enums;

namespace FactoryMS.Application.Services;

public class FurnaceService : BaseService<Furnace, IFurnaceRepository>, IFurnaceService
{
    private readonly IMapper _mapper;

    public FurnaceService(IFurnaceRepository repository, IMapper mapper) : base(repository)
    {
        _mapper = mapper;
    }

    public async Task<IEnumerable<FurnaceResponseDto>> GetAllAsync()
    {
        var furnaces = await Repository.GetAllAsync();
        return _mapper.Map<IEnumerable<FurnaceResponseDto>>(furnaces);
    }

    public async Task<IEnumerable<FurnaceResponseDto>> GetAvailableAsync()
    {
        var furnaces = await Repository.GetAvailableFurnacesAsync();
        return _mapper.Map<IEnumerable<FurnaceResponseDto>>(furnaces);
    }

    public async Task<FurnaceResponseDto> GetByIdAsync(int id)
    {
        var furnace = await Repository.GetWithCurrentOrderAsync(id)
            ?? throw new KeyNotFoundException($"Furnace with ID {id} not found.");
        return _mapper.Map<FurnaceResponseDto>(furnace);
    }

    public async Task<FurnaceResponseDto> CreateAsync(CreateFurnaceDto dto)
    {
        var furnace = new Furnace
        {
            Name = dto.Name,
            Status = FurnaceStatus.Available
        };

        await Repository.AddAsync(furnace);
        await Repository.SaveChangesAsync();
        return _mapper.Map<FurnaceResponseDto>(furnace);
    }

    public async Task<FurnaceResponseDto> UpdateStatusAsync(int id, UpdateFurnaceStatusDto dto)
    {
        var furnace = await Repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Furnace with ID {id} not found.");

        if (furnace.Status == FurnaceStatus.InUse)
            throw new InvalidOperationException("Cannot manually change the status of a furnace that is in use by an order. Update the order status instead.");

        if (dto.Status == FurnaceStatus.InUse)
            throw new InvalidOperationException("Cannot manually set a furnace to InUse. Assign a furnace by moving a coil order to InProcess.");

        furnace.Status = dto.Status;

        if (dto.Status == FurnaceStatus.Available)
        {
            furnace.EstimatedFreeAt = null;
        }
        else if (dto.EstimatedFreeAt.HasValue)
        {
            furnace.EstimatedFreeAt = dto.EstimatedFreeAt.Value;
        }

        furnace.UpdatedAt = DateTime.UtcNow;

        Repository.Update(furnace);
        await Repository.SaveChangesAsync();
        return _mapper.Map<FurnaceResponseDto>(furnace);
    }

    public async Task DeleteAsync(int id)
    {
        var furnace = await Repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Furnace with ID {id} not found.");

        if (furnace.Status == FurnaceStatus.InUse)
            throw new InvalidOperationException("Cannot delete a furnace that is currently in use.");

        Repository.Delete(furnace);
        await Repository.SaveChangesAsync();
    }
}
