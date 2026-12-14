namespace CalculatorApp;

/// <summary>
/// .NET kennt keine "InvalidArgumentException" (die Aufgabenstellung verlangt sie aber),
/// deshalb wird sie hier als eigene Exception von ArgumentException abgeleitet.
/// </summary>
public class InvalidArgumentException : ArgumentException
{
    public InvalidArgumentException(string message) : base(message) { }
}
