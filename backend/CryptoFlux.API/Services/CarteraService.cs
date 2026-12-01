using Microsoft.EntityFrameworkCore;
using CryptoFlux.API.Data;
using CryptoFlux.API.DTOs;
using CryptoFlux.API.Interfaces;

namespace CryptoFlux.API.Services;

public class CarteraService : ICarteraService
{
    private readonly AppDbContext _context;
    private readonly ICryptoPriceService _priceService;

    public CarteraService(AppDbContext context, ICryptoPriceService priceService)
    {
        _context = context;
        _priceService = priceService;
    }

    public async Task<CarteraResponseDto> ObtenerCarteraAsync(int? clienteId)
    {
        var query = _context.Transacciones.AsQueryable();

        if (clienteId.HasValue)
            query = query.Where(t => t.ClienteId == clienteId);

        var transacciones = await query.ToListAsync();

        var holdings = new Dictionary<string, decimal>();

        foreach (var t in transacciones)
        {
            var code = t.CryptoCode.ToUpper();
            if (!holdings.ContainsKey(code))
                holdings[code] = 0;

            if (t.Action.ToLower() == "purchase")
                holdings[code] += t.CryptoAmount;
            else if (t.Action.ToLower() == "sale")
                holdings[code] -= t.CryptoAmount;
        }

        var criptomonedas = new List<CarteraItemDto>();
        decimal totalCartera = 0;

        foreach (var holding in holdings)
        {
            if (holding.Value <= 0)
                continue;

            var cotizacion = await _priceService.GetQuoteAsync(holding.Key);
            if (cotizacion == null)
                throw new InvalidOperationException($"No se pudo obtener la cotizacion de {holding.Key}.");

            var precio = cotizacion.TotalBid;
            var valor = Math.Round(holding.Value * precio, 2);

            criptomonedas.Add(new CarteraItemDto
            {
                CryptoCode = holding.Key,
                CantidadActual = holding.Value,
                PrecioActual = precio,
                ValorEnDinero = valor
            });

            totalCartera += valor;
        }

        return new CarteraResponseDto
        {
            Criptomonedas = criptomonedas,
            TotalCartera = totalCartera
        };
    }
}
