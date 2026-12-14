using System.Text.RegularExpressions;
using Moq;

namespace CalculatorApp.Tests;

/// <summary>
/// Aufgabe 5-12: Gültige und ungültige Ausdrücke werden je in einem parametrischen Test geprüft.
/// Der Regex-Matcher im Mock entscheidet, welcher Ausdruck gültig ist.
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

        // Zuletzt definierter, passender Setup gewinnt → zuerst "ungültig", dann Regex
        _evaluator.Setup(m => m.ExpressionValidate(It.IsAny<string>())).Returns(false);
        _evaluator.Setup(m => m.ExpressionValidate(It.IsRegex(ValidExpressionPattern))).Returns(true);

        _uut = new Calculator(_exProvider.Object, _evaluator.Object);
    }

    [TestMethod]
    [DataRow("1 + 2", 3.0)]
    [DataRow("1+2", 3.0)]
    [DataRow("   10 - 4", 6.0)]
    [DataRow("4.5 * 2", 9.0)]
    [DataRow("10 / 4", 2.5)]
    [DataRow("0.5 + 0.25", 0.75)]
    public void Eval_ValidExpression_ReturnsResultOfEvaluator(string expression, double expected)
    {
        // Arrange
        _evaluator.Setup(m => m.ExpressionEvaluate(expression)).Returns(expected);

        // Act
        double result = _uut.Eval(expression);

        // Assert
        Assert.AreEqual(expected, result, 1e-9);
        _evaluator.Verify(m => m.ExpressionValidate(expression), Times.Once);
        _evaluator.Verify(m => m.ExpressionEvaluate(expression), Times.Once);
        _evaluator.VerifyNoOtherCalls();
        _exProvider.VerifyNoOtherCalls();
    }

    [TestMethod]
    [DataRow("", DisplayName = "leerer String")]
    [DataRow("1 + ", DisplayName = "zweiter Operand fehlt")]
    [DataRow("+ 2", DisplayName = "erster Operand fehlt")]
    [DataRow("1 + 2 + 3", DisplayName = "mehr als eine Operation")]
    [DataRow("1 % 2", DisplayName = "unbekannter Operator")]
    [DataRow("-1 + 2", DisplayName = "negative Zahl (vom Regex nicht erlaubt)")]
    [DataRow("1 + 2 ", DisplayName = "Leerzeichen am Ende (vom Regex nicht erlaubt)")]
    [DataRow("eins plus zwei", DisplayName = "Text")]
    public void Eval_InvalidExpression_ThrowsAndDoesNotEvaluate(string expression)
    {
        // Act & Assert
        Assert.ThrowsException<InvalidArgumentException>(() => _uut.Eval(expression));
        _evaluator.Verify(m => m.ExpressionValidate(expression), Times.Once);
        _evaluator.Verify(m => m.ExpressionEvaluate(It.IsAny<string>()), Times.Never);
        _evaluator.VerifyNoOtherCalls();
    }

    /// <summary>
    /// Alternative aus Teil 7 (Lambda in Returns), ebenfalls parametrisch:
    /// Erwartung "gültig/ungültig" kommt als Parameter mit.
    /// </summary>
    [TestMethod]
    [DataRow("1 + 2", true)]
    [DataRow("4.5*2", true)]
    [DataRow("1 + 2 + 3", false)]
    [DataRow("abc", false)]
    public void Eval_WithLambdaValidation_ThrowsOnlyForInvalidExpressions(string expression, bool isValid)
    {
        // Arrange
        Mock<IExpressionEvaluator> evaluator = new();
        evaluator.Setup(m => m.ExpressionValidate(It.IsAny<string>()))
                 .Returns((string expr) => expr is not null && Regex.IsMatch(expr, ValidExpressionPattern));
        evaluator.Setup(m => m.ExpressionEvaluate(It.IsAny<string>())).Returns(42);
        var uut = new Calculator(_exProvider.Object, evaluator.Object);

        // Act & Assert
        if (isValid)
        {
            Assert.AreEqual(42, uut.Eval(expression), 1e-9);
            evaluator.Verify(m => m.ExpressionEvaluate(expression), Times.Once);
        }
        else
        {
            Assert.ThrowsException<InvalidArgumentException>(() => uut.Eval(expression));
            evaluator.Verify(m => m.ExpressionEvaluate(It.IsAny<string>()), Times.Never);
        }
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
