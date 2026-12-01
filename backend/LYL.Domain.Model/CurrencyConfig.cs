namespace LYL.Domain.Model;

public class CurrencyConfig
{
    public string Code { get; set; } = "EUR";
    public string Symbol { get; set; } = "€";
    public decimal ExchangeRate { get; set; } = 1.0m;

    public CurrencyConfig Clone()
    {
        return new CurrencyConfig
        {
            Code = Code,
            Symbol = Symbol,
            ExchangeRate = ExchangeRate
        };
    }
}
