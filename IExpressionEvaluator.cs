namespace CalculatorApp;

public interface IExpressionEvaluator
{
    /// <summary>Liefert true, wenn der Ausdruck evaluiert werden kann.</summary>
    bool ExpressionValidate(string expression);

    /// <summary>Liefert das Ergebnis des Ausdrucks.</summary>
    double ExpressionEvaluate(string expression);
}
