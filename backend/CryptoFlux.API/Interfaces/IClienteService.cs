using CryptoFlux.API.DTOs;

namespace CryptoFlux.API.Interfaces;

public interface IClienteService
{
    Task<IEnumerable<ClienteResponseDto>> GetAllAsync();
    Task<ClienteResponseDto> CreateAsync(ClienteRequestDto dto);
}
