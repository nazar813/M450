using Moq;

namespace CalculatorApp.Tests;

/// <summary>
/// Aufgabe 5-12: Die Umrechnungstests aus 5-11 (CHF→USD, USD→CHF, Betrag 0, Kurs 2 …)
/// hatten identische Abläufe. Neu: ein parametrischer Test mit Betrag, Währungen und Kurs.
/// </summary>
[TestClass]
public class CalculatorConvertMoqTests
{
    private const double Delta = 1e-9;

    [TestMethod]
    [DataRow(10.0, Currency.CHF, Currency.USD, 2.0, 20.0, DisplayName = "CHF→USD mit Kurs 2 (aus Teil 4)")]
    [DataRow(10.0, Currency.CHF, Currency.USD, 1.25, 12.5, DisplayName = "CHF→USD realistisch")]
    [DataRow(10.0, Currency.USD, Currency.CHF, 0.80, 8.0, DisplayName = "USD→CHF realistisch")]
    [DataRow(10.0, Currency.EUR, Currency.CHF, 0.94, 9.4, DisplayName = "EUR→CHF realistisch")]
    [DataRow(0.0, Currency.CHF, Currency.USD, 1.25, 0.0, DisplayName = "Grenzwert: Betrag 0")]
    [DataRow(-10.0, Currency.CHF, Currency.USD, 1.25, -12.5, DisplayName = "Negativer Betrag (z. B. Gutschrift)")]
    [DataRow(0.01, Currency.CHF, Currency.USD, 1.25, 0.0125, DisplayName = "Grenzwert: 1 Rappen")]
    public void Convert_DifferentCurrencies_ReturnsAmountTimesRate(
        double amount, Currency from, Currency to, double rate, double expected)
    {
        // Arrange
        Mock<IExchangeRateProvider> exProvider = new();
        exProvider.Setup(m => m.GetRate(from, to)).Returns(rate);
        var uut = new Calculator(exProvider.Object);

        // Act
        double result = uut.Convert(amount, from, to);

        // Assert
        Assert.AreEqual(expected, result, Delta);
        exProvider.Verify(m => m.GetRate(from, to), Times.Once);
        exProvider.VerifyNoOtherCalls();
    }

    [TestMethod]
    [DataRow(Currency.CHF)]
    [DataRow(Currency.USD)]
    [DataRow(Currency.EUR)]
    public void Convert_SameCurrency_ReturnsAmountWithoutAskingProvider(Currency currency)
    {
        // Arrange
        Mock<IExchangeRateProvider> exProvider = new();
        var uut = new Calculator(exProvider.Object);

        // Act
        double result = uut.Convert(10, currency, currency);

        // Assert
        Assert.AreEqual(10, result, Delta);
        exProvider.VerifyNoOtherCalls();
    }

    /// <summary>
    /// Bleibt ein Einzeltest: Der Ablauf (zwei Umrechnungen hintereinander) unterscheidet
    /// sich von den anderen Tests, ein Zusammenfassen würde den Test unleserlich machen.
    /// </summary>
    [TestMethod]
    public void Convert_ChfToUsdAndBack_ReturnsOriginalAmount()
    {
        // Arrange
        Mock<IExchangeRateProvider> exProvider = new();
        exProvider.Setup(m => m.GetRate(Currency.CHF, Currency.USD)).Returns(1.25);
        exProvider.Setup(m => m.GetRate(Currency.USD, Currency.CHF)).Returns(0.80);
        var uut = new Calculator(exProvider.Object);

        // Act
        double usd = uut.Convert(10, Currency.CHF, Currency.USD);
        double chf = uut.Convert(usd, Currency.USD, Currency.CHF);

        // Assert
        Assert.AreEqual(10, chf, Delta);
        exProvider.Verify(m => m.GetRate(Currency.CHF, Currency.USD), Times.Once);
        exProvider.Verify(m => m.GetRate(Currency.USD, Currency.CHF), Times.Once);
        exProvider.VerifyNoOtherCalls();
    }
}
