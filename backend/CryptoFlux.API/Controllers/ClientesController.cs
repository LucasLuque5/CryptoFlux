using Microsoft.AspNetCore.Mvc;
using CryptoFlux.API.DTOs;
using CryptoFlux.API.Interfaces;

namespace CryptoFlux.API.Controllers;

[ApiController]
[Route("[controller]")]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _service;

    public ClientesController(IClienteService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClienteResponseDto>>> GetAll()
    {
        var clientes = await _service.GetAllAsync();
        return Ok(clientes);
    }

    [HttpPost]
    public async Task<ActionResult<ClienteResponseDto>> Create([FromBody] ClienteRequestDto dto)
    {
        try
        {
            var cliente = await _service.CreateAsync(dto);
            return Created($"/clientes/{cliente.Id}", cliente);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
