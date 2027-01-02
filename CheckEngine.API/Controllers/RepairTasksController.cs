using System.ComponentModel.DataAnnotations;
using CheckEngine.Shared;
using CheckEngine.Shared.Dtos;
using CheckEngine.Shared.Services;
using Microsoft.AspNetCore.Mvc;

namespace CheckEngine.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RepairTasksController : ControllerBase
{
    private readonly IRepairTaskService _repairTaskService;
    private readonly ILogger<RepairTasksController> _logger;

    public RepairTasksController(IRepairTaskService repairTaskService, ILogger<RepairTasksController> logger)
    {
        _repairTaskService = repairTaskService;
        _logger = logger;
    }

    // GET api/repairtasks
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceResponse<List<RepairTaskDto>>>> GetRepairTasks()
    {
        var response = await _repairTaskService.GetRepairTasksAsync();
        return Ok(response);
    }

    // GET api/repairtasks/search?text=wymiana&page=1&pageSize=10
    // Zły numer lub rozmiar strony odrzuca [ApiController] i sam zwraca 400.
    [HttpGet("search")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ServiceResponse<RepairTaskSearchResult>>> SearchRepairTasks(
        [FromQuery] string? text,
        [FromQuery, Range(1, 1000000, ErrorMessage = "Numer strony musi być od 1 do 1000000.")] int page = 1,
        [FromQuery, Range(1, 50, ErrorMessage = "Rozmiar strony musi być od 1 do 50.")] int pageSize = 10)
    {
        var response = await _repairTaskService.SearchRepairTasksAsync(text, page, pageSize);
        return Ok(response);
    }

    // GET api/repairtasks/5
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ServiceResponse<RepairTaskDto>>> GetRepairTask([FromRoute] int id)
    {
        var response = await _repairTaskService.GetRepairTaskAsync(id);

        if (!response.Success)
        {
            return NotFound(response);
        }

        return Ok(response);
    }

    // POST api/repairtasks
    // Błędne dane odrzuca wcześniej [ApiController] i sam zwraca 400.
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ServiceResponse<RepairTaskDto>>> CreateRepairTask([FromBody] RepairTaskDto repairTaskDto)
    {
        var response = await _repairTaskService.CreateRepairTaskAsync(repairTaskDto);

        // 201 z nagłówkiem Location, czyli adresem nowej usługi.
        return CreatedAtAction(nameof(GetRepairTask), new { id = response.Data!.Id }, response);
    }

    // PUT api/repairtasks/5
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ServiceResponse<RepairTaskDto>>> UpdateRepairTask([FromRoute] int id, [FromBody] RepairTaskDto repairTaskDto)
    {
        if (id != repairTaskDto.Id)
        {
            _logger.LogWarning("Nie zmieniono usługi: id w adresie to {RouteId}, a w treści {BodyId}.", id, repairTaskDto.Id);
            return BadRequest(ServiceResponse<RepairTaskDto>.Fail("Id w adresie i w treści muszą być takie same."));
        }

        var response = await _repairTaskService.UpdateRepairTaskAsync(repairTaskDto);

        if (!response.Success)
        {
            return NotFound(response);
        }

        return Ok(response);
    }

    // DELETE api/repairtasks/5
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ServiceResponse<bool>>> DeleteRepairTask([FromRoute] int id)
    {
        // Najpierw sprawdzamy, czy usługa istnieje, żeby odróżnić 404 od 400.
        var repairTaskResponse = await _repairTaskService.GetRepairTaskAsync(id);

        if (!repairTaskResponse.Success)
        {
            return NotFound(ServiceResponse<bool>.Fail(repairTaskResponse.Message));
        }

        var response = await _repairTaskService.DeleteRepairTaskAsync(id);

        if (!response.Success)
        {
            return BadRequest(response);
        }

        return Ok(response);
    }
}
