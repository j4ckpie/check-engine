using System.ComponentModel.DataAnnotations;
using CheckEngine.Shared;
using CheckEngine.Shared.Dtos;
using CheckEngine.Shared.Models;
using CheckEngine.Shared.Services;
using Microsoft.AspNetCore.Mvc;

namespace CheckEngine.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RepairOrdersController : ControllerBase
{
    private readonly IRepairOrderService _repairOrderService;
    private readonly IRepairTaskService _repairTaskService;
    private readonly ILogger<RepairOrdersController> _logger;

    public RepairOrdersController(IRepairOrderService repairOrderService, IRepairTaskService repairTaskService, ILogger<RepairOrdersController> logger)
    {
        _repairOrderService = repairOrderService;
        _repairTaskService = repairTaskService;
        _logger = logger;
    }

    // GET api/repairorders
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceResponse<List<RepairOrderDto>>>> GetRepairOrders()
    {
        var response = await _repairOrderService.GetRepairOrdersAsync();
        return Ok(response);
    }

    // GET api/repairorders/search?text=bmw&status=1&page=1&pageSize=10
    // Zły status, numer lub rozmiar strony odrzuca [ApiController] i sam zwraca 400.
    [HttpGet("search")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ServiceResponse<RepairOrderSearchResult>>> SearchRepairOrders(
        [FromQuery] string? text,
        [FromQuery] RepairOrderStatus? status,
        [FromQuery, Range(1, 1000000, ErrorMessage = "Numer strony musi być od 1 do 1000000.")] int page = 1,
        [FromQuery, Range(1, 50, ErrorMessage = "Rozmiar strony musi być od 1 do 50.")] int pageSize = 10)
    {
        var response = await _repairOrderService.SearchRepairOrdersAsync(text, status, page, pageSize);
        return Ok(response);
    }

    // GET api/repairorders/5
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ServiceResponse<RepairOrderDto>>> GetRepairOrder([FromRoute] int id)
    {
        var response = await _repairOrderService.GetRepairOrderAsync(id);

        if (!response.Success)
        {
            return NotFound(response);
        }

        return Ok(response);
    }

    // POST api/repairorders
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ServiceResponse<RepairOrderDto>>> CreateRepairOrder([FromBody] RepairOrderDto repairOrderDto)
    {
        var response = await _repairOrderService.CreateRepairOrderAsync(repairOrderDto);

        if (!response.Success)
        {
            // 400: pojazd nie istnieje, ma już otwarte zlecenie albo data jest z przyszłości.
            return BadRequest(response);
        }

        return CreatedAtAction(nameof(GetRepairOrder), new { id = response.Data!.Id }, response);
    }

    // PUT api/repairorders/5
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ServiceResponse<RepairOrderDto>>> UpdateRepairOrder([FromRoute] int id, [FromBody] RepairOrderDto repairOrderDto)
    {
        if (id != repairOrderDto.Id)
        {
            _logger.LogWarning("Nie zmieniono zlecenia: id w adresie to {RouteId}, a w treści {BodyId}.", id, repairOrderDto.Id);
            return BadRequest(ServiceResponse<RepairOrderDto>.Fail("Id w adresie i w treści muszą być takie same."));
        }

        // Najpierw sprawdzamy, czy zlecenie istnieje, żeby odróżnić 404 od 400.
        var repairOrderResponse = await _repairOrderService.GetRepairOrderAsync(id);

        if (!repairOrderResponse.Success)
        {
            return NotFound(repairOrderResponse);
        }

        var response = await _repairOrderService.UpdateRepairOrderAsync(repairOrderDto);

        if (!response.Success)
        {
            // 400: zlecenie jest zamknięte, wybrany pojazd nie pasuje albo data jest z przyszłości.
            return BadRequest(response);
        }

        return Ok(response);
    }

    // POST api/repairorders/5/tasks/3
    [HttpPost("{id:int}/tasks/{taskId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ServiceResponse<RepairOrderDto>>> AddTask([FromRoute] int id, [FromRoute] int taskId)
    {
        // Najpierw sprawdzamy zlecenie i usługę, żeby odróżnić 404 od 400.
        var repairOrderResponse = await _repairOrderService.GetRepairOrderAsync(id);

        if (!repairOrderResponse.Success)
        {
            return NotFound(repairOrderResponse);
        }

        var repairTaskResponse = await _repairTaskService.GetRepairTaskAsync(taskId);

        if (!repairTaskResponse.Success)
        {
            return NotFound(repairTaskResponse);
        }

        var response = await _repairOrderService.AddTaskAsync(id, taskId);

        if (!response.Success)
        {
            // 400: zlecenie jest zamknięte albo ma już tę usługę.
            return BadRequest(response);
        }

        return Ok(response);
    }

    // DELETE api/repairorders/5/tasks/3
    [HttpDelete("{id:int}/tasks/{taskId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ServiceResponse<RepairOrderDto>>> RemoveTask([FromRoute] int id, [FromRoute] int taskId)
    {
        // Najpierw sprawdzamy zlecenie i usługę, żeby odróżnić 404 od 400.
        var repairOrderResponse = await _repairOrderService.GetRepairOrderAsync(id);

        if (!repairOrderResponse.Success)
        {
            return NotFound(repairOrderResponse);
        }

        var repairTaskResponse = await _repairTaskService.GetRepairTaskAsync(taskId);

        if (!repairTaskResponse.Success)
        {
            return NotFound(repairTaskResponse);
        }

        var response = await _repairOrderService.RemoveTaskAsync(id, taskId);

        if (!response.Success)
        {
            // 400: zlecenie jest zamknięte albo nie ma tej usługi.
            return BadRequest(response);
        }

        return Ok(response);
    }

    // PUT api/repairorders/5/close
    [HttpPut("{id:int}/close")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ServiceResponse<RepairOrderDto>>> CloseRepairOrder([FromRoute] int id)
    {
        // Najpierw sprawdzamy, czy zlecenie istnieje, żeby odróżnić 404 od 400.
        var repairOrderResponse = await _repairOrderService.GetRepairOrderAsync(id);

        if (!repairOrderResponse.Success)
        {
            return NotFound(repairOrderResponse);
        }

        var response = await _repairOrderService.CloseRepairOrderAsync(id);

        if (!response.Success)
        {
            // 400: zlecenie nie ma usług albo jest już zamknięte.
            return BadRequest(response);
        }

        return Ok(response);
    }
}
