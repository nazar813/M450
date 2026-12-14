namespace CalculatorApp.Tests;

/// <summary>
/// Teil 2: Selbst geschriebenes Test-Double (Stub).
/// Liefert unabhängig von den Währungen immer den Kurs 2.
/// </summary>
public class ExchangeRateStub : IExchangeRateProvider
{
    public double GetRate(Currency from, Currency to)
    {
        return 2;
    }
}
