using Moq;

namespace CalculatorApp.Tests;

/// <summary>
/// Teil 8: Sequenzen von Rückgabewerten (SetupSequence) und out-Parameter.
/// </summary>
[TestClass]
public class CalculatorCollectDataTests
{
    // Moq braucht für out-Parameter einen eigenen Delegate-Typ, wenn der Wert
    // bei jedem Aufruf anders sein soll (siehe Moq Quickstart, "ref/out").
    private delegate bool GetValueReturns(out int value);

    private Calculator _uut = null!;

    [TestInitialize]
    public void Setup()
    {
        _uut = new Calculator(new Mock<IExchangeRateProvider>().Object);
    }

    /// <summary>
    /// Erzeugt einen DataService-Mock, der die übergebenen Werte der Reihe nach liefert.
    /// Ist die Warteschlange leer, liefern GetFirst/GetNext false.
    /// </summary>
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

    [TestMethod]
    public void CollectDataFrom_NoData_ReturnsZero()
    {
        // Arrange
        var dataService = CreateDataService();

        // Act
        double result = _uut.CollectDataFrom(dataService.Object);

        // Assert
        Assert.AreEqual(0, result, 1e-9);
        dataService.Verify(m => m.GetFirst(out It.Ref<int>.IsAny), Times.Once);
        // Ohne ersten Wert darf GetNext nicht aufgerufen werden
        dataService.Verify(m => m.GetNext(out It.Ref<int>.IsAny), Times.Never);
        dataService.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void CollectDataFrom_SingleValue_ReturnsValue()
    {
        // Arrange
        var dataService = CreateDataService(42);

        // Act
        double result = _uut.CollectDataFrom(dataService.Object);

        // Assert
        Assert.AreEqual(42, result, 1e-9);
        dataService.Verify(m => m.GetFirst(out It.Ref<int>.IsAny), Times.Once);
        dataService.Verify(m => m.GetNext(out It.Ref<int>.IsAny), Times.Once);
        dataService.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void CollectDataFrom_SeveralValues_ReturnsSum()
    {
        // Arrange
        var dataService = CreateDataService(1, 2, 3, 4);

        // Act
        double result = _uut.CollectDataFrom(dataService.Object);

        // Assert
        Assert.AreEqual(10, result, 1e-9);
        dataService.Verify(m => m.GetFirst(out It.Ref<int>.IsAny), Times.Once);
        // 3 weitere Werte + 1 Aufruf, der false liefert
        dataService.Verify(m => m.GetNext(out It.Ref<int>.IsAny), Times.Exactly(4));
        dataService.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void CollectDataFrom_NegativeValues_ReturnsSum()
    {
        // Arrange
        var dataService = CreateDataService(10, -3, -7, 5);

        // Act
        double result = _uut.CollectDataFrom(dataService.Object);

        // Assert
        Assert.AreEqual(5, result, 1e-9);
    }

    [TestMethod]
    public void CollectDataFrom_ValuesNearIntMax_NoOverflow()
    {
        // Arrange: die Summe passt nicht mehr in einen int, wird aber als double korrekt summiert
        var dataService = CreateDataService(int.MaxValue, int.MaxValue);

        // Act
        double result = _uut.CollectDataFrom(dataService.Object);

        // Assert
        Assert.AreEqual(2.0 * int.MaxValue, result, 1e-3);
    }

    [TestMethod]
    public void CollectDataFrom_WithSetupSequence_ReturnsSum()
    {
        // Arrange
        // SetupSequence legt eine Folge von Rückgabewerten fest: true, true, false.
        // Einschränkung: Der out-Wert wird beim Setup fix festgelegt (hier immer 5).
        // Für unterschiedliche out-Werte siehe CreateDataService() mit Delegate.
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
    public void CollectDataFrom_DoesNotOpenOrCloseDataService()
    {
        // Arrange
        var dataService = CreateDataService(1, 2);

        // Act
        _uut.CollectDataFrom(dataService.Object);

        // Assert: Öffnen/Schliessen ist Sache des Aufrufers (der Calculator kennt keinen Pfad)
        dataService.Verify(m => m.Open(It.IsAny<string>()), Times.Never);
        dataService.Verify(m => m.Close(), Times.Never);
    }

    [TestMethod]
    public void CollectDataFrom_Null_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.ThrowsException<ArgumentNullException>(() => _uut.CollectDataFrom(null!));
    }
}
