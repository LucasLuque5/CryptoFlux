using CryptoFlux.API.DTOs;

namespace CryptoFlux.API.Interfaces;

public interface ITransaccionService
{
    Task<IEnumerable<TransaccionResponseDto>> GetAllAsync(int? clienteId);
    Task<TransaccionResponseDto?> GetByIdAsync(int id);
    Task<TransaccionResponseDto> CreateAsync(TransaccionRequestDto dto);
    Task<bool> UpdateAsync(int id, TransaccionUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}
