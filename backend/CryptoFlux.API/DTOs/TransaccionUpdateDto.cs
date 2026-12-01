namespace CryptoFlux.API.DTOs;

public class TransaccionUpdateDto
{
    public int? ClienteId { get; set; }
    public string? CryptoCode { get; set; }
    public string? Action { get; set; }
    public decimal? CryptoAmount { get; set; }
    public decimal? Money { get; set; }
    public DateTime? DateTime { get; set; }
}
