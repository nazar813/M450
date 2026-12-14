using Moq;

namespace CalculatorApp.Tests;

/// <summary>
/// Aufgabe 5-12: Die Tests "keine Daten", "ein Wert", "mehrere Werte", "negative Werte"
/// und "Werte nahe int.MaxValue" hatten den gleichen Ablauf. Da Arrays in [DataRow]
/// unübersichtlich werden, kommen die Testdaten hier aus einer [DynamicData]-Quelle.
/// </summary>
[TestClass]
public class CalculatorCollectDataTests
{
    private delegate bool GetValueReturns(out int value);

    private Calculator _uut = null!;

    [TestInitialize]
    public void Setup()
    {
        _uut = new Calculator(new Mock<IExchangeRateProvider>().Object);
    }

    private static Mock<IDataService> CreateDataService(params int[] values)
    {
        var queue = new Queue<int>(values);
        Mock<IDataService> dataService = new();

        dataService.Setup(m => m.GetFirst(out It.Ref<int>.IsAny))
                   .Returns(new GetValueReturns((out int value) => queue.TryDequeue(out value)));
        dataService.Setup(m => m.GetNext(out It.Ref<int>.IsAny))
                   .Returns(new GetValueReturns((out int value) => queue.TryDequeue(out value)));

        return dataService;
    }

    /// <summary>
    /// Testdaten: { Werte, erwartete Summe, erwartete Anzahl GetNext-Aufrufe }
    /// </summary>
    public static IEnumerable<object[]> DataSets => new[]
    {
        new object[] { Array.Empty<int>(),                 0.0,                0 },
        new object[] { new[] { 42 },                       42.0,               1 },
        new object[] { new[] { 1, 2, 3, 4 },               10.0,               4 },
        new object[] { new[] { 10, -3, -7, 5 },            5.0,                4 },
        new object[] { new[] { 0, 0, 0 },                  0.0,                3 },
        new object[] { new[] { int.MaxValue, int.MaxValue }, 2.0 * int.MaxValue, 2 },
        new object[] { new[] { int.MinValue, int.MinValue }, 2.0 * int.MinValue, 2 },
    };

    public static string GetDisplayName(System.Reflection.MethodInfo method, object[] data)
        => $"{method.Name}([{string.Join(", ", (int[])data[0])}])";

    [TestMethod]
    [DynamicData(nameof(DataSets), DynamicDataSourceType.Property,
                 DynamicDataDisplayName = nameof(GetDisplayName))]
    public void CollectDataFrom_ReturnsSumOfAllValues(int[] values, double expectedSum, int expectedGetNextCalls)
    {
        // Arrange
        var dataService = CreateDataService(values);

        // Act
        double result = _uut.CollectDataFrom(dataService.Object);

        // Assert
        Assert.AreEqual(expectedSum, result, 1e-3);
        dataService.Verify(m => m.GetFirst(out It.Ref<int>.IsAny), Times.Once);
        dataService.Verify(m => m.GetNext(out It.Ref<int>.IsAny), Times.Exactly(expectedGetNextCalls));
        // Open/Close darf der Calculator nicht aufrufen → VerifyNoOtherCalls deckt das ab
        dataService.VerifyNoOtherCalls();
    }

    /// <summary>
    /// Bleibt ein Einzeltest: Zeigt SetupSequence und hat einen anderen Arrange-Teil.
    /// </summary>
    [TestMethod]
    public void CollectDataFrom_WithSetupSequence_ReturnsSum()
    {
        // Arrange
        int first = 1;
        int next = 5;
        Mock<IDataService> dataService = new();
        dataService.Setup(m => m.GetFirst(out first)).Returns(true);
        dataService.SetupSequence(m => m.GetNext(out next))
                   .Returns(true)
                   .Returns(true)
                   .Returns(false);

        // Act
        double result = _uut.CollectDataFrom(dataService.Object);

        // Assert: 1 + 5 + 5
        Assert.AreEqual(11, result, 1e-9);
        dataService.Verify(m => m.GetNext(out next), Times.Exactly(3));
    }

    [TestMethod]
    public void CollectDataFrom_Null_ThrowsArgumentNullException()
    {
        Assert.ThrowsException<ArgumentNullException>(() => _uut.CollectDataFrom(null!));
    }
}
