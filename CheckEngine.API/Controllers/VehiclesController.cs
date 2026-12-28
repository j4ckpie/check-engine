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

    public VehiclesController(IVehicleService vehicleService)
    {
        _vehicleService = vehicleService;
    }

    // GET api/vehicles
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceResponse<List<VehicleDto>>>> GetVehicles()
    {
        var response = await _vehicleService.GetVehiclesAsync();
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
}
