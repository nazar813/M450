namespace CalculatorApp.Tests;

/// <summary>
/// Teil 2: Test mit dem selbst geschriebenen ExchangeRateStub.
/// </summary>
[TestClass]
public class CalculatorStubTests
{
    [TestMethod]
    public void Convert_10ChfToUsd_WithStub_Returns20()
    {
        // Arrange
        var uut = new Calculator(new ExchangeRateStub());

        // Act
        double result = uut.Convert(10, Currency.CHF, Currency.USD);

        // Assert
        Assert.AreEqual(20, result, 1e-9);
    }
}
