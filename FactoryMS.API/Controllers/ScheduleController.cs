using FactoryMS.Application.DTOs.Schedule;
using FactoryMS.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FactoryMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "OwnerOnly")]
public class ScheduleController : ControllerBase
{
    private readonly IScheduleService _scheduleService;

    public ScheduleController(IScheduleService scheduleService)
    {
        _scheduleService = scheduleService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ScheduleItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ScheduleItemDto>>> GetSchedule()
    {
        var schedule = await _scheduleService.GetScheduleAsync();
        return Ok(schedule);
    }
}
