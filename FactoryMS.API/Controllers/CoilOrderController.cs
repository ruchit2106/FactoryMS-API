using FactoryMS.Application.DTOs.CoilOrder;
using FactoryMS.Application.Interfaces.Services;
using FactoryMS.Domain.Enums;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FactoryMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "OwnerOnly")]
public class CoilOrderController : ControllerBase
{
    private readonly ICoilOrderService _coilOrderService;
    private readonly IValidator<CreateCoilOrderDto> _createValidator;
    private readonly IValidator<UpdateCoilOrderDto> _updateValidator;

    public CoilOrderController(
        ICoilOrderService coilOrderService,
        IValidator<CreateCoilOrderDto> createValidator,
        IValidator<UpdateCoilOrderDto> updateValidator)
    {
        _coilOrderService = coilOrderService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    [ProducesResponseType(200)]
    public async Task<ActionResult<IEnumerable<CoilOrderResponseDto>>> GetAll(
        [FromQuery] CoilOrderStatus? status,
        [FromQuery] int? companyId)
    {
        var orders = await _coilOrderService.GetAllAsync(status, companyId);
        return Ok(orders);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<CoilOrderResponseDto>> GetById(int id)
    {
        try
        {
            var order = await _coilOrderService.GetByIdAsync(id);
            return Ok(order);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }

    [HttpPost]
    [ProducesResponseType(201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<CoilOrderResponseDto>> Create([FromBody] CreateCoilOrderDto dto)
    {
        var validation = await _createValidator.ValidateAsync(dto);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

        try
        {
            var order = await _coilOrderService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<CoilOrderResponseDto>> Update(int id, [FromBody] UpdateCoilOrderDto dto)
    {
        var validation = await _updateValidator.ValidateAsync(dto);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

        try
        {
            var order = await _coilOrderService.UpdateAsync(id, dto);
            return Ok(order);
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

    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<CoilOrderResponseDto>> UpdateStatus(int id, [FromBody] UpdateCoilOrderStatusDto dto)
    {
        try
        {
            var order = await _coilOrderService.UpdateStatusAsync(id, dto);
            return Ok(order);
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
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<ActionResult> Delete(int id)
    {
        try
        {
            await _coilOrderService.DeleteAsync(id);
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
