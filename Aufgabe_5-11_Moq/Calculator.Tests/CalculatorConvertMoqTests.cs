using Moq;

namespace CalculatorApp.Tests;

/// <summary>
/// Teil 3 bis Teil 6: Währungsumrechnung mit einem Moq-Mock statt dem eigenen Stub.
/// </summary>
[TestClass]
public class CalculatorConvertMoqTests
{
    // Realistische Kurse (Teil 5). Die beiden Kurse sind zueinander invers: 1.25 * 0.8 = 1
    private const double ChfToUsd = 1.25;
    private const double UsdToChf = 0.80;

    // ---- Teil 3 / Teil 4 ----

    [TestMethod]
    public void Convert_10ChfToUsd_WithMoq_Returns20()
    {
        // Arrange
        Mock<IExchangeRateProvider> exProvider = new();
        // Teil 4: nur dieser Setup wird gebraucht, Convert(.., CHF, USD) ruft GetRate(CHF, USD) auf.
        exProvider.Setup(m => m.GetRate(Currency.CHF, Currency.USD)).Returns(2);
        // Die zweite Zeile aus der Aufgabe ist falsch (siehe Antworten.md, Teil 4):
        // exProvider.Setup(m => m.GetRate(Currency.USD, Currency.CHF)).Returns(2);
        var uut = new Calculator(exProvider.Object);

        // Act
        double result = uut.Convert(10, Currency.CHF, Currency.USD);

        // Assert
        Assert.AreEqual(20, result, 1e-9);
        // Teil 6: genau ein Aufruf mit den erwarteten Argumenten, sonst nichts
        exProvider.Verify(m => m.GetRate(Currency.CHF, Currency.USD), Times.Once);
        exProvider.VerifyNoOtherCalls();
    }

    // ---- Teil 5: Umrechnung in beide Richtungen mit realistischen Kursen ----

    [TestMethod]
    public void Convert_10ChfToUsd_Returns12_5()
    {
        // Arrange
        Mock<IExchangeRateProvider> exProvider = new();
        exProvider.Setup(m => m.GetRate(Currency.CHF, Currency.USD)).Returns(ChfToUsd);
        exProvider.Setup(m => m.GetRate(Currency.USD, Currency.CHF)).Returns(UsdToChf);
        var uut = new Calculator(exProvider.Object);

        // Act
        double result = uut.Convert(10, Currency.CHF, Currency.USD);

        // Assert
        Assert.AreEqual(12.5, result, 1e-9);
        exProvider.Verify(m => m.GetRate(Currency.CHF, Currency.USD), Times.Once);
        exProvider.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void Convert_10UsdToChf_Returns8()
    {
        // Arrange
        Mock<IExchangeRateProvider> exProvider = new();
        exProvider.Setup(m => m.GetRate(Currency.CHF, Currency.USD)).Returns(ChfToUsd);
        exProvider.Setup(m => m.GetRate(Currency.USD, Currency.CHF)).Returns(UsdToChf);
        var uut = new Calculator(exProvider.Object);

        // Act
        double result = uut.Convert(10, Currency.USD, Currency.CHF);

        // Assert
        Assert.AreEqual(8, result, 1e-9);
        exProvider.Verify(m => m.GetRate(Currency.USD, Currency.CHF), Times.Once);
        exProvider.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void Convert_ChfToUsdAndBack_ReturnsOriginalAmount()
    {
        // Arrange
        Mock<IExchangeRateProvider> exProvider = new();
        exProvider.Setup(m => m.GetRate(Currency.CHF, Currency.USD)).Returns(ChfToUsd);
        exProvider.Setup(m => m.GetRate(Currency.USD, Currency.CHF)).Returns(UsdToChf);
        var uut = new Calculator(exProvider.Object);

        // Act
        double usd = uut.Convert(10, Currency.CHF, Currency.USD);
        double chf = uut.Convert(usd, Currency.USD, Currency.CHF);

        // Assert
        Assert.AreEqual(10, chf, 1e-9);
        exProvider.Verify(m => m.GetRate(Currency.CHF, Currency.USD), Times.Once);
        exProvider.Verify(m => m.GetRate(Currency.USD, Currency.CHF), Times.Once);
        exProvider.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void Convert_SameCurrency_ReturnsAmountWithoutAskingProvider()
    {
        // Arrange
        Mock<IExchangeRateProvider> exProvider = new();
        var uut = new Calculator(exProvider.Object);

        // Act
        double result = uut.Convert(10, Currency.CHF, Currency.CHF);

        // Assert
        Assert.AreEqual(10, result, 1e-9);
        // Teil 6: Hier lässt sich das Verhalten nur über die Verifikation prüfen:
        // Der Provider darf gar nicht aufgerufen werden.
        exProvider.Verify(m => m.GetRate(It.IsAny<Currency>(), It.IsAny<Currency>()), Times.Never);
        exProvider.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void Convert_ZeroAmount_ReturnsZero()
    {
        // Arrange
        Mock<IExchangeRateProvider> exProvider = new();
        exProvider.Setup(m => m.GetRate(Currency.CHF, Currency.USD)).Returns(ChfToUsd);
        var uut = new Calculator(exProvider.Object);

        // Act
        double result = uut.Convert(0, Currency.CHF, Currency.USD);

        // Assert
        Assert.AreEqual(0, result, 1e-9);
        exProvider.Verify(m => m.GetRate(Currency.CHF, Currency.USD), Times.Once);
        exProvider.VerifyNoOtherCalls();
    }
}
