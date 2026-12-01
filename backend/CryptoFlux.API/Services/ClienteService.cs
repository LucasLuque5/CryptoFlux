using Microsoft.EntityFrameworkCore;
using CryptoFlux.API.Data;
using CryptoFlux.API.DTOs;
using CryptoFlux.API.Interfaces;
using CryptoFlux.API.Models;

namespace CryptoFlux.API.Services;

public class ClienteService : IClienteService
{
    private readonly AppDbContext _context;

    public ClienteService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ClienteResponseDto>> GetAllAsync()
    {
        var clientes = await _context.Clientes
            .OrderBy(c => c.Nombre)
            .ToListAsync();

        return clientes.Select(ToDto);
    }

    public async Task<ClienteResponseDto> CreateAsync(ClienteRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre))
            throw new InvalidOperationException("El nombre es obligatorio.");

        if (string.IsNullOrWhiteSpace(dto.Email) || !dto.Email.Contains('@') || !dto.Email.Contains('.'))
            throw new InvalidOperationException("El email no es valido.");

        var cliente = new Cliente
        {
            Nombre = dto.Nombre.Trim(),
            Email = dto.Email.Trim()
        };

        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();

        return ToDto(cliente);
    }

    private static ClienteResponseDto ToDto(Cliente c)
    {
        return new ClienteResponseDto
        {
            Id = c.Id,
            Nombre = c.Nombre,
            Email = c.Email
        };
    }
}
