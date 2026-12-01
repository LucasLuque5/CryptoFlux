using Microsoft.EntityFrameworkCore;
using CryptoFlux.API.Data;
using CryptoFlux.API.DTOs;
using CryptoFlux.API.Interfaces;
using CryptoFlux.API.Models;

namespace CryptoFlux.API.Services;

public class TransaccionService : ITransaccionService
{
    private static readonly string[] CriptosValidas = { "btc", "eth", "usdc" };
    private static readonly string[] AccionesValidas = { "purchase", "sale" };

    private readonly AppDbContext _context;
    private readonly ICryptoPriceService _priceService;

    public TransaccionService(AppDbContext context, ICryptoPriceService priceService)
    {
        _context = context;
        _priceService = priceService;
    }

    public async Task<IEnumerable<TransaccionResponseDto>> GetAllAsync(int? clienteId)
    {
        var query = _context.Transacciones.AsQueryable();

        if (clienteId.HasValue)
            query = query.Where(t => t.ClienteId == clienteId);

        var transacciones = await query
            .OrderByDescending(t => t.DateTime)
            .ToListAsync();

        return transacciones.Select(ToDto);
    }

    public async Task<TransaccionResponseDto?> GetByIdAsync(int id)
    {
        var transaccion = await _context.Transacciones.FindAsync(id);
        if (transaccion == null) return null;

        return ToDto(transaccion);
    }

    public async Task<TransaccionResponseDto> CreateAsync(TransaccionRequestDto dto)
    {
        Validar(dto.CryptoCode, dto.Action, dto.CryptoAmount, dto.DateTime);
        await ValidarClienteAsync(dto.ClienteId);

        if (dto.Action == "sale")
        {
            var saldo = await ObtenerSaldoAsync(dto.ClienteId, dto.CryptoCode);
            if (dto.CryptoAmount > saldo)
                throw new InvalidOperationException(
                    $"Saldo insuficiente. El cliente tiene {saldo} {dto.CryptoCode.ToUpper()} y quiere vender {dto.CryptoAmount}.");
        }

        var cotizacion = await _priceService.GetQuoteAsync(dto.CryptoCode);
        if (cotizacion == null)
            throw new InvalidOperationException("No se pudo obtener la cotizacion de la criptomoneda.");

        var precio = dto.Action == "purchase" ? cotizacion.TotalAsk : cotizacion.TotalBid;

        var transaccion = new Transaccion
        {
            ClienteId = dto.ClienteId,
            CryptoCode = dto.CryptoCode,
            Action = dto.Action,
            CryptoAmount = dto.CryptoAmount,
            Money = Math.Round(dto.CryptoAmount * precio, 2),
            DateTime = dto.DateTime
        };

        _context.Transacciones.Add(transaccion);
        await _context.SaveChangesAsync();

        return ToDto(transaccion);
    }

    public async Task<bool> UpdateAsync(int id, TransaccionUpdateDto dto)
    {
        var transaccion = await _context.Transacciones.FindAsync(id);
        if (transaccion == null) return false;

        transaccion.ClienteId = dto.ClienteId ?? transaccion.ClienteId;
        transaccion.CryptoCode = dto.CryptoCode ?? transaccion.CryptoCode;
        transaccion.Action = dto.Action ?? transaccion.Action;
        transaccion.CryptoAmount = dto.CryptoAmount ?? transaccion.CryptoAmount;
        transaccion.Money = dto.Money ?? transaccion.Money;
        transaccion.DateTime = dto.DateTime ?? transaccion.DateTime;

        Validar(transaccion.CryptoCode, transaccion.Action, transaccion.CryptoAmount, transaccion.DateTime);
        await ValidarClienteAsync(transaccion.ClienteId);

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var transaccion = await _context.Transacciones.FindAsync(id);
        if (transaccion == null) return false;

        _context.Transacciones.Remove(transaccion);
        await _context.SaveChangesAsync();
        return true;
    }

    private static void Validar(string cryptoCode, string action, decimal cryptoAmount, DateTime dateTime)
    {
        if (!CriptosValidas.Contains(cryptoCode))
            throw new InvalidOperationException("La criptomoneda no es valida.");

        if (!AccionesValidas.Contains(action))
            throw new InvalidOperationException("La accion debe ser purchase o sale.");

        if (cryptoAmount <= 0)
            throw new InvalidOperationException("La cantidad debe ser mayor a 0.");

        if (dateTime == default)
            throw new InvalidOperationException("La fecha es obligatoria.");
    }

    private async Task ValidarClienteAsync(int clienteId)
    {
        var existe = await _context.Clientes.AnyAsync(c => c.Id == clienteId);
        if (!existe)
            throw new InvalidOperationException("El cliente no existe.");
    }

    private async Task<decimal> ObtenerSaldoAsync(int clienteId, string cryptoCode)
    {
        var compras = await _context.Transacciones
            .Where(t => t.ClienteId == clienteId && t.CryptoCode == cryptoCode && t.Action == "purchase")
            .SumAsync(t => t.CryptoAmount);

        var ventas = await _context.Transacciones
            .Where(t => t.ClienteId == clienteId && t.CryptoCode == cryptoCode && t.Action == "sale")
            .SumAsync(t => t.CryptoAmount);

        return compras - ventas;
    }

    private static TransaccionResponseDto ToDto(Transaccion t)
    {
        return new TransaccionResponseDto
        {
            Id = t.Id,
            ClienteId = t.ClienteId,
            CryptoCode = t.CryptoCode,
            Action = t.Action,
            CryptoAmount = t.CryptoAmount,
            Money = t.Money,
            DateTime = t.DateTime
        };
    }
}
