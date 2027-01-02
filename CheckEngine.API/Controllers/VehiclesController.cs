using System.ComponentModel.DataAnnotations;
using CheckEngine.Shared;
using CheckEngine.Shared.Dtos;
using CheckEngine.Shared.Services;
using Microsoft.AspNetCore.Mvc;

namespace CheckEngine.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VehiclesController : ControllerBase
{
    private readonly IVehicleService _vehicleService;
    private readonly ICustomerService _customerService;
    private readonly ILogger<VehiclesController> _logger;

    public VehiclesController(IVehicleService vehicleService, ICustomerService customerService, ILogger<VehiclesController> logger)
    {
        _vehicleService = vehicleService;
        _customerService = customerService;
        _logger = logger;
    }

    // GET api/vehicles
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceResponse<List<VehicleDto>>>> GetVehicles()
    {
        var response = await _vehicleService.GetVehiclesAsync();
        return Ok(response);
    }

    // GET api/vehicles/search?text=bmw&page=1&pageSize=10
    // Zły numer lub rozmiar strony odrzuca [ApiController] i sam zwraca 400.
    [HttpGet("search")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ServiceResponse<VehicleSearchResult>>> SearchVehicles(
        [FromQuery] string? text,
        [FromQuery, Range(1, 1000000, ErrorMessage = "Numer strony musi być od 1 do 1000000.")] int page = 1,
        [FromQuery, Range(1, 50, ErrorMessage = "Rozmiar strony musi być od 1 do 50.")] int pageSize = 10)
    {
        var response = await _vehicleService.SearchVehiclesAsync(text, page, pageSize);
        return Ok(response);
    }

    // GET api/vehicles/5
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ServiceResponse<VehicleDto>>> GetVehicle([FromRoute] int id)
    {
        var response = await _vehicleService.GetVehicleAsync(id);

        if (!response.Success)
        {
            return NotFound(response);
        }

        return Ok(response);
    }

    // POST api/vehicles
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ServiceResponse<VehicleDto>>> CreateVehicle([FromBody] VehicleDto vehicleDto)
    {
        // Najpierw sprawdzamy klienta, żeby odróżnić 400 od 409.
        var customerResponse = await _customerService.GetCustomerAsync(vehicleDto.CustomerId);

        if (!customerResponse.Success)
        {
            _logger.LogWarning("Nie dodano pojazdu, bo klient {CustomerId} nie istnieje.", vehicleDto.CustomerId);
            return BadRequest(ServiceResponse<VehicleDto>.Fail("Wybrany klient nie istnieje."));
        }

        var response = await _vehicleService.CreateVehicleAsync(vehicleDto);

        if (!response.Success)
        {
            // 409: dane są poprawne, ale taki VIN jest już w bazie.
            return Conflict(response);
        }

        return CreatedAtAction(nameof(GetVehicle), new { id = response.Data!.Id }, response);
    }

    // PUT api/vehicles/5
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ServiceResponse<VehicleDto>>> UpdateVehicle([FromRoute] int id, [FromBody] VehicleDto vehicleDto)
    {
        if (id != vehicleDto.Id)
        {
            _logger.LogWarning("Nie zmieniono pojazdu: id w adresie to {RouteId}, a w treści {BodyId}.", id, vehicleDto.Id);
            return BadRequest(ServiceResponse<VehicleDto>.Fail("Id w adresie i w treści muszą być takie same."));
        }

        // Najpierw sprawdzamy pojazd i klienta, żeby odróżnić 404 i 400 od 409.
        var vehicleResponse = await _vehicleService.GetVehicleAsync(id);

        if (!vehicleResponse.Success)
        {
            return NotFound(vehicleResponse);
        }

        var customerResponse = await _customerService.GetCustomerAsync(vehicleDto.CustomerId);

        if (!customerResponse.Success)
        {
            _logger.LogWarning("Nie zmieniono pojazdu {VehicleId}, bo klient {CustomerId} nie istnieje.", id, vehicleDto.CustomerId);
            return BadRequest(ServiceResponse<VehicleDto>.Fail("Wybrany klient nie istnieje."));
        }

        var response = await _vehicleService.UpdateVehicleAsync(vehicleDto);

        if (!response.Success)
        {
            return Conflict(response);
        }

        return Ok(response);
    }

    // DELETE api/vehicles/5
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ServiceResponse<bool>>> DeleteVehicle([FromRoute] int id)
    {
        // Najpierw sprawdzamy, czy pojazd istnieje, żeby odróżnić 404 od 400.
        var vehicleResponse = await _vehicleService.GetVehicleAsync(id);

        if (!vehicleResponse.Success)
        {
            return NotFound(ServiceResponse<bool>.Fail(vehicleResponse.Message));
        }

        var response = await _vehicleService.DeleteVehicleAsync(id);

        if (!response.Success)
        {
            return BadRequest(response);
        }

        return Ok(response);
    }
}
