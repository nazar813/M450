using Moq;

namespace CalculatorApp.Tests;

/// <summary>
/// Aufgabe 5-12: Die Grundrechenarten-Tests hatten alle den gleichen Ablauf
/// (Calculator erzeugen → Methode aufrufen → Ergebnis vergleichen).
/// Jetzt gibt es pro Operation nur noch eine Testmethode, die Fälle stehen als [DataRow].
/// </summary>
[TestClass]
public class CalculatorArithmeticTests
{
    private const double Delta = 1e-9;
    private Calculator _uut = null!;

    [TestInitialize]
    public void Setup()
    {
        _uut = new Calculator(new Mock<IExchangeRateProvider>().Object);
    }

    [TestMethod]
    [DataRow(2.0, 3.0, 5.0, DisplayName = "Add: zwei positive Zahlen")]
    [DataRow(2.0, -3.0, -1.0, DisplayName = "Add: positiv + negativ")]
    [DataRow(-2.0, -3.0, -5.0, DisplayName = "Add: zwei negative Zahlen")]
    [DataRow(7.0, 0.0, 7.0, DisplayName = "Add: neutrales Element 0")]
    [DataRow(0.1, 0.2, 0.3, DisplayName = "Add: Dezimalzahlen (Delta wegen double)")]
    public void Add_ReturnsSum(double a, double b, double expected)
    {
        // Act
        double result = _uut.Add(a, b);

        // Assert
        Assert.AreEqual(expected, result, Delta);
    }

    [TestMethod]
    [DataRow(7.0, 3.0, 4.0, DisplayName = "Subtract: grösser minus kleiner")]
    [DataRow(3.0, 7.0, -4.0, DisplayName = "Subtract: kleiner minus grösser")]
    [DataRow(5.0, 0.0, 5.0, DisplayName = "Subtract: minus 0")]
    [DataRow(-5.0, -5.0, 0.0, DisplayName = "Subtract: gleiche Zahlen")]
    public void Subtract_ReturnsDifference(double a, double b, double expected)
    {
        // Act
        double result = _uut.Subtract(a, b);

        // Assert
        Assert.AreEqual(expected, result, Delta);
    }

    [TestMethod]
    [DataRow(3.0, 4.0, 12.0, DisplayName = "Multiply: zwei positive Zahlen")]
    [DataRow(3.0, -4.0, -12.0, DisplayName = "Multiply: positiv * negativ")]
    [DataRow(-3.0, -4.0, 12.0, DisplayName = "Multiply: zwei negative Zahlen")]
    [DataRow(3.0, 0.0, 0.0, DisplayName = "Multiply: mal 0")]
    [DataRow(3.0, 1.0, 3.0, DisplayName = "Multiply: neutrales Element 1")]
    public void Multiply_ReturnsProduct(double a, double b, double expected)
    {
        // Act
        double result = _uut.Multiply(a, b);

        // Assert
        Assert.AreEqual(expected, result, Delta);
    }

    [TestMethod]
    [DataRow(10.0, 4.0, 2.5, DisplayName = "Divide: Ergebnis mit Nachkommastelle")]
    [DataRow(-10.0, 4.0, -2.5, DisplayName = "Divide: negativer Dividend")]
    [DataRow(10.0, -4.0, -2.5, DisplayName = "Divide: negativer Divisor")]
    [DataRow(0.0, 5.0, 0.0, DisplayName = "Divide: 0 geteilt durch Zahl")]
    [DataRow(1.0, 1e-9, 1e9, DisplayName = "Divide: Grenzwert sehr kleiner Divisor")]
    public void Divide_ReturnsQuotient(double a, double b, double expected)
    {
        // Act
        double result = _uut.Divide(a, b);

        // Assert
        Assert.AreEqual(expected, result, 1e-3);
    }

    [TestMethod]
    [DataRow(10.0, DisplayName = "Divide durch 0: positiver Dividend")]
    [DataRow(-10.0, DisplayName = "Divide durch 0: negativer Dividend")]
    [DataRow(0.0, DisplayName = "Divide durch 0: 0 / 0")]
    public void Divide_ByZero_ThrowsDivideByZeroException(double dividend)
    {
        // Act & Assert
        Assert.ThrowsException<DivideByZeroException>(() => _uut.Divide(dividend, 0));
    }
}
