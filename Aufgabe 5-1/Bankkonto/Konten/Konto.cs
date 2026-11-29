namespace Bankkonto;

/// <summary>
/// Abstrakte Basisklasse mit der Grundfunktionalität aus Aufgabe 2-4.
/// Die Spezialisierungen legen Zinssätze, Überzug und Bezugsregeln fest.
/// </summary>
public abstract class Konto : IKonto
{
    private decimal _aufgelaufeneHabenzinsen;
    private decimal _aufgelaufeneSollzinsen;

    protected Konto(string kontonummer, IDatumsquelle datumsquelle)
    {
        if (string.IsNullOrWhiteSpace(kontonummer))
            throw new ArgumentException("Kontonummer darf nicht leer sein.", nameof(kontonummer));
        Kontonummer = kontonummer;
        Datumsquelle = datumsquelle ?? throw new ArgumentNullException(nameof(datumsquelle));
    }

    public string Kontonummer { get; }
    public decimal Saldo { get; private set; }

    public abstract decimal Habenzinssatz { get; }
    public virtual decimal Sollzinssatz => 0m;

    /// <summary>Bis zu diesem Betrag darf der Saldo negativ werden. Standard: kein Überzug.</summary>
    public virtual decimal Ueberzugslimite => 0m;

    public decimal AufgelaufeneHabenzinsen => _aufgelaufeneHabenzinsen;
    public decimal AufgelaufeneSollzinsen => _aufgelaufeneSollzinsen;

    protected IDatumsquelle Datumsquelle { get; }

    public void Einzahlen(decimal betrag)
    {
        PruefePositivenBetrag(betrag);
        Saldo += betrag;
    }

    public void Abheben(decimal betrag)
    {
        PruefePositivenBetrag(betrag);
        string? grund = PruefeBezug(betrag);
        if (grund != null)
            throw new InvalidOperationException(grund);

        Saldo -= betrag;
        NachBezug(betrag);
    }

    public bool KannAbheben(decimal betrag) => betrag > 0 && PruefeBezug(betrag) == null;

    public void ZinsenTaeglichBerechnen()
    {
        if (Saldo > 0)
            _aufgelaufeneHabenzinsen += Saldo * Habenzinssatz / 365m;
        else if (Saldo < 0)
            _aufgelaufeneSollzinsen += -Saldo * Sollzinssatz / 365m;
    }

    public void Jahresabschluss()
    {
        Saldo += Math.Round(_aufgelaufeneHabenzinsen, 2);
        Saldo -= Math.Round(_aufgelaufeneSollzinsen, 2);
        _aufgelaufeneHabenzinsen = 0m;
        _aufgelaufeneSollzinsen = 0m;
        BeiJahresabschluss();
    }

    /// <summary>
    /// Prüft, ob ein Bezug erlaubt ist. Gibt null zurück, wenn ja, sonst den Ablehnungsgrund.
    /// Basisregel: Saldo darf die Überzugslimite nicht unterschreiten.
    /// </summary>
    protected virtual string? PruefeBezug(decimal betrag)
    {
        if (Saldo - betrag < -Ueberzugslimite)
            return Ueberzugslimite == 0m
                ? "Das Konto kann nicht überzogen werden."
                : $"Die Überzugslimite von {Ueberzugslimite} würde überschritten.";
        return null;
    }

    /// <summary>Hook nach einem erfolgreichen Bezug.</summary>
    protected virtual void NachBezug(decimal betrag) { }

    /// <summary>Hook für kontospezifische Aktionen beim Jahresabschluss (z.B. Gebühren).</summary>
    protected virtual void BeiJahresabschluss() { }

    /// <summary>Belastet Gebühren, unabhängig von Bezugsregeln und Überzugslimite.</summary>
    protected void GebuehrBelasten(decimal gebuehr)
    {
        PruefePositivenBetrag(gebuehr);
        Saldo -= gebuehr;
    }

    private static void PruefePositivenBetrag(decimal betrag)
    {
        if (betrag <= 0)
            throw new ArgumentOutOfRangeException(nameof(betrag), "Betrag muss grösser als 0 sein.");
    }
}
