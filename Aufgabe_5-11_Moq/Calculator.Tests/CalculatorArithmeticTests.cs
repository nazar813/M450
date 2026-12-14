using Moq;

namespace CalculatorApp.Tests;

/// <summary>
/// Grundrechenarten aus Aufgabe 5-10 (einzelne Tests, in 5-12 werden sie zusammengefasst).
/// </summary>
[TestClass]
public class CalculatorArithmeticTests
{
    private Calculator _uut = null!;

    [TestInitialize]
    public void Setup()
    {
        _uut = new Calculator(new Mock<IExchangeRateProvider>().Object);
    }

    [TestMethod]
    public void Add_TwoPositiveNumbers_ReturnsSum()
    {
        Assert.AreEqual(5, _uut.Add(2, 3), 1e-9);
    }

    [TestMethod]
    public void Add_PositiveAndNegative_ReturnsSum()
    {
        Assert.AreEqual(-1, _uut.Add(2, -3), 1e-9);
    }

    [TestMethod]
    public void Add_Zero_ReturnsOtherNumber()
    {
        Assert.AreEqual(7, _uut.Add(7, 0), 1e-9);
    }

    [TestMethod]
    public void Subtract_TwoNumbers_ReturnsDifference()
    {
        Assert.AreEqual(4, _uut.Subtract(7, 3), 1e-9);
    }

    [TestMethod]
    public void Subtract_LargerFromSmaller_ReturnsNegative()
    {
        Assert.AreEqual(-4, _uut.Subtract(3, 7), 1e-9);
    }

    [TestMethod]
    public void Multiply_TwoNumbers_ReturnsProduct()
    {
        Assert.AreEqual(12, _uut.Multiply(3, 4), 1e-9);
    }

    [TestMethod]
    public void Multiply_ByZero_ReturnsZero()
    {
        Assert.AreEqual(0, _uut.Multiply(3, 0), 1e-9);
    }

    [TestMethod]
    public void Divide_TwoNumbers_ReturnsQuotient()
    {
        Assert.AreEqual(2.5, _uut.Divide(10, 4), 1e-9);
    }

    [TestMethod]
    public void Divide_ByZero_ThrowsDivideByZeroException()
    {
        Assert.ThrowsException<DivideByZeroException>(() => _uut.Divide(10, 0));
    }

    [TestMethod]
    public void Divide_ZeroByZero_ThrowsDivideByZeroException()
    {
        Assert.ThrowsException<DivideByZeroException>(() => _uut.Divide(0, 0));
    }
}
