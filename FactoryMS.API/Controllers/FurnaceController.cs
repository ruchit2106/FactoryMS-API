using FactoryMS.Application.DTOs.Furnace;
using FactoryMS.Application.Interfaces.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FactoryMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "OwnerOnly")]
public class FurnaceController : ControllerBase
{
    private readonly IFurnaceService _furnaceService;
    private readonly IValidator<CreateFurnaceDto> _createValidator;

    public FurnaceController(IFurnaceService furnaceService, IValidator<CreateFurnaceDto> createValidator)
    {
        _furnaceService = furnaceService;
        _createValidator = createValidator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<FurnaceResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<FurnaceResponseDto>>> GetAll()
    {
        var furnaces = await _furnaceService.GetAllAsync();
        return Ok(furnaces);
    }

    [HttpGet("available")]
    [ProducesResponseType(typeof(IEnumerable<FurnaceResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<FurnaceResponseDto>>> GetAvailable()
    {
        var furnaces = await _furnaceService.GetAvailableAsync();
        return Ok(furnaces);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(FurnaceResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FurnaceResponseDto>> GetById(int id)
    {
        try
        {
            var furnace = await _furnaceService.GetByIdAsync(id);
            return Ok(furnace);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }

    [HttpPost]
    [ProducesResponseType(typeof(FurnaceResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(IEnumerable<string>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<FurnaceResponseDto>> Create([FromBody] CreateFurnaceDto dto)
    {
        var validation = await _createValidator.ValidateAsync(dto);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

        var furnace = await _furnaceService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = furnace.Id }, furnace);
    }

    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(FurnaceResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<FurnaceResponseDto>> UpdateStatus(int id, [FromBody] UpdateFurnaceStatusDto dto)
    {
        try
        {
            var furnace = await _furnaceService.UpdateStatusAsync(id, dto);
            return Ok(furnace);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> Delete(int id)
    {
        try
        {
            await _furnaceService.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
