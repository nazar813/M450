namespace CalculatorApp;

public class Calculator
{
    // Teil 1: Abhängigkeiten werden per Konstruktor injiziert (Dependency Injection)
    private readonly IExchangeRateProvider _exchangeRateProvider;
    private readonly IExpressionEvaluator? _expressionEvaluator;

    public Calculator(IExchangeRateProvider exchangeRateProvider)
        : this(exchangeRateProvider, null)
    {
    }

    // Teil 7: Der IExpressionEvaluator wird ebenfalls bei der Konstruktion übergeben
    public Calculator(IExchangeRateProvider exchangeRateProvider, IExpressionEvaluator? expressionEvaluator)
    {
        _exchangeRateProvider = exchangeRateProvider
            ?? throw new ArgumentNullException(nameof(exchangeRateProvider));
        _expressionEvaluator = expressionEvaluator;
    }

    // ---- Grundrechenarten (aus Aufgabe 5-10) ----

    public double Add(double a, double b) => a + b;

    public double Subtract(double a, double b) => a - b;

    public double Multiply(double a, double b) => a * b;

    public double Divide(double a, double b)
    {
        if (b == 0)
        {
            throw new DivideByZeroException("Division durch 0 ist nicht erlaubt.");
        }
        return a / b;
    }

    // ---- Teil 2 / Teil 5: Währungsumrechnung ----

    public double Convert(double amount, Currency from, Currency to)
    {
        // Gleiche Währung: kein Kurs nötig, der Provider wird nicht angefragt
        if (from == to)
        {
            return amount;
        }

        double rate = _exchangeRateProvider.GetRate(from, to);
        return amount * rate;
    }

    // ---- Teil 7: Ausdruck auswerten (Calculator als Fassade) ----

    public double Eval(string expression)
    {
        if (_expressionEvaluator is null)
        {
            throw new InvalidOperationException("Es wurde kein IExpressionEvaluator übergeben.");
        }

        if (!_expressionEvaluator.ExpressionValidate(expression))
        {
            throw new InvalidArgumentException($"Der Ausdruck '{expression}' kann nicht ausgewertet werden.");
        }

        return _expressionEvaluator.ExpressionEvaluate(expression);
    }

    // ---- Teil 8: Daten von einem IDataService aufsummieren ----
    // Annahme: Der Aufrufer übergibt einen bereits geöffneten DataService.
    // Der Calculator kennt keinen Pfad und ruft deshalb weder Open() noch Close() auf.

    public double CollectDataFrom(IDataService dataService)
    {
        ArgumentNullException.ThrowIfNull(dataService);

        if (!dataService.GetFirst(out int value))
        {
            return 0;
        }

        double sum = value;
        while (dataService.GetNext(out value))
        {
            sum += value;
        }

        return sum;
    }
}
