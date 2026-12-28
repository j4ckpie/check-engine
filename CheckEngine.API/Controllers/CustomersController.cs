using System.ComponentModel.DataAnnotations;
using CheckEngine.Shared;
using CheckEngine.Shared.Models;
using CheckEngine.Shared.Services;
using Microsoft.AspNetCore.Mvc;

namespace CheckEngine.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomersController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    // GET api/customers
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceResponse<List<Customer>>>> GetCustomers()
    {
        var response = await _customerService.GetCustomersAsync();
        return Ok(response);
    }

    // GET api/customers/search?text=kow&page=1&pageSize=10
    // Zły numer lub rozmiar strony odrzuca [ApiController] i sam zwraca 400.
    [HttpGet("search")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ServiceResponse<CustomerSearchResult>>> SearchCustomers(
        [FromQuery] string? text,
        [FromQuery, Range(1, 1000000, ErrorMessage = "Numer strony musi być od 1 do 1000000.")] int page = 1,
        [FromQuery, Range(1, 50, ErrorMessage = "Rozmiar strony musi być od 1 do 50.")] int pageSize = 10)
    {
        var response = await _customerService.SearchCustomersAsync(text, page, pageSize);
        return Ok(response);
    }

    // GET api/customers/5
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ServiceResponse<Customer>>> GetCustomer([FromRoute] int id)
    {
        var response = await _customerService.GetCustomerAsync(id);

        if (!response.Success)
        {
            return NotFound(response);
        }

        return Ok(response);
    }

    // POST api/customers
    // Błędne dane odrzuca wcześniej [ApiController] i sam zwraca 400.
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ServiceResponse<Customer>>> CreateCustomer([FromBody] Customer customer)
    {
        var response = await _customerService.CreateCustomerAsync(customer);

        // 201 z nagłówkiem Location, czyli adresem nowego klienta.
        return CreatedAtAction(nameof(GetCustomer), new { id = response.Data!.Id }, response);
    }

    // PUT api/customers/5
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ServiceResponse<Customer>>> UpdateCustomer([FromRoute] int id, [FromBody] Customer customer)
    {
        if (id != customer.Id)
        {
            return BadRequest(ServiceResponse<Customer>.Fail("Id w adresie i w treści muszą być takie same."));
        }

        var response = await _customerService.UpdateCustomerAsync(customer);

        if (!response.Success)
        {
            return NotFound(response);
        }

        return Ok(response);
    }

    // DELETE api/customers/5
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ServiceResponse<bool>>> DeleteCustomer([FromRoute] int id)
    {
        // Najpierw sprawdzamy, czy klient istnieje, żeby odróżnić 404 od 400.
        var customerResponse = await _customerService.GetCustomerAsync(id);

        if (!customerResponse.Success)
        {
            return NotFound(customerResponse);
        }

        var response = await _customerService.DeleteCustomerAsync(id);

        if (!response.Success)
        {
            return BadRequest(response);
        }

        return Ok(response);
    }
}
