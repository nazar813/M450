namespace CalculatorApp;

/// <summary>
/// Liefert den Umrechnungskurs von einer Währung in eine andere.
/// GetRate(CHF, USD) = wie viele USD man für 1 CHF erhält.
/// </summary>
public interface IExchangeRateProvider
{
    double GetRate(Currency from, Currency to);
}
