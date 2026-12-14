using System.Text.RegularExpressions;
using Moq;

namespace CalculatorApp.Tests;

/// <summary>
/// Teil 7: Argument Matching mit It.IsRegex() bzw. einer Lambda-Funktion in Returns().
/// </summary>
[TestClass]
public class CalculatorEvalTests
{
    private const string ValidExpressionPattern = @"^\s*\d+(\.\d+)?\s*(\+|\-|\*|\/)\s*\d+(\.\d+)?$";

    private Mock<IExchangeRateProvider> _exProvider = null!;
    private Mock<IExpressionEvaluator> _evaluator = null!;
    private Calculator _uut = null!;

    [TestInitialize]
    public void Setup()
    {
        _exProvider = new Mock<IExchangeRateProvider>();
        _evaluator = new Mock<IExpressionEvaluator>();

        // Variante 1: Argument Matching mit It.IsRegex().
        // Reihenfolge ist wichtig: der zuletzt definierte, passende Setup gewinnt.
        // Zuerst also "alles ist ungültig", danach "was dem Regex entspricht, ist gültig".
        _evaluator.Setup(m => m.ExpressionValidate(It.IsAny<string>())).Returns(false);
        _evaluator.Setup(m => m.ExpressionValidate(It.IsRegex(ValidExpressionPattern))).Returns(true);

        _evaluator.Setup(m => m.ExpressionEvaluate("1 + 2")).Returns(3);

        _uut = new Calculator(_exProvider.Object, _evaluator.Object);
    }

    [TestMethod]
    public void Eval_ValidExpression_ReturnsResultOfEvaluator()
    {
        // Arrange (siehe TestInitialize)

        // Act
        double result = _uut.Eval("1 + 2");

        // Assert
        Assert.AreEqual(3, result, 1e-9);
        _evaluator.Verify(m => m.ExpressionValidate("1 + 2"), Times.Once);
        _evaluator.Verify(m => m.ExpressionEvaluate("1 + 2"), Times.Once);
        _evaluator.VerifyNoOtherCalls();
        _exProvider.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void Eval_InvalidExpression_ThrowsInvalidArgumentException()
    {
        // Arrange
        const string expression = "1 + ";

        // Act & Assert
        Assert.ThrowsException<InvalidArgumentException>(() => _uut.Eval(expression));
        _evaluator.Verify(m => m.ExpressionValidate(expression), Times.Once);
        // Bei ungültigem Ausdruck darf ExpressionEvaluate nie aufgerufen werden
        _evaluator.Verify(m => m.ExpressionEvaluate(It.IsAny<string>()), Times.Never);
        _evaluator.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void Eval_TextInsteadOfNumbers_ThrowsInvalidArgumentException()
    {
        // Act & Assert
        Assert.ThrowsException<InvalidArgumentException>(() => _uut.Eval("eins plus zwei"));
        _evaluator.Verify(m => m.ExpressionEvaluate(It.IsAny<string>()), Times.Never);
    }

    [TestMethod]
    public void Eval_ValidExpression_WithLambdaInReturns_ReturnsResult()
    {
        // Arrange
        // Variante 2: Die Validierung wird als Lambda an Returns() übergeben.
        // Moq übergibt das tatsächliche Argument an die Lambda-Funktion.
        Mock<IExpressionEvaluator> evaluator = new();
        evaluator.Setup(m => m.ExpressionValidate(It.IsAny<string>()))
                 .Returns((string expr) => expr is not null && Regex.IsMatch(expr, ValidExpressionPattern));
        evaluator.Setup(m => m.ExpressionEvaluate("4.5 * 2")).Returns(9);
        var uut = new Calculator(_exProvider.Object, evaluator.Object);

        // Act
        double result = uut.Eval("4.5 * 2");

        // Assert
        Assert.AreEqual(9, result, 1e-9);
        evaluator.Verify(m => m.ExpressionValidate("4.5 * 2"), Times.Once);
        evaluator.Verify(m => m.ExpressionEvaluate("4.5 * 2"), Times.Once);
        evaluator.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void Eval_InvalidExpression_WithLambdaInReturns_Throws()
    {
        // Arrange
        Mock<IExpressionEvaluator> evaluator = new();
        evaluator.Setup(m => m.ExpressionValidate(It.IsAny<string>()))
                 .Returns((string expr) => expr is not null && Regex.IsMatch(expr, ValidExpressionPattern));
        var uut = new Calculator(_exProvider.Object, evaluator.Object);

        // Act & Assert
        Assert.ThrowsException<InvalidArgumentException>(() => uut.Eval("1 + 2 + 3"));
        evaluator.Verify(m => m.ExpressionEvaluate(It.IsAny<string>()), Times.Never);
    }

    [TestMethod]
    public void Eval_WithoutEvaluator_ThrowsInvalidOperationException()
    {
        // Arrange
        var uut = new Calculator(_exProvider.Object);

        // Act & Assert
        Assert.ThrowsException<InvalidOperationException>(() => uut.Eval("1 + 2"));
    }
}
