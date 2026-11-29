namespace Bankkonto;

/// <summary>
/// Liefert das aktuelle Datum. Wird von der Bank implementiert, damit das Datum
/// in Tests manipuliert werden kann (siehe Tipp in der Aufgabe).
/// </summary>
public interface IDatumsquelle
{
    DateTime Heute { get; }
}
