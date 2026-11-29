namespace Bankkonto;

/// <summary>
/// R6: nur für Jugendliche unter 20. R7: kein Überzug. R8: Vorzugszins.
/// R10: gebührenfrei. R13: definierte Bezugslimite pro Bezug.
/// </summary>
public class Jugendkonto : Konto
{
    public const decimal Vorzugszins = 0.025m; // 2.5 %
    public const int Hoechstalter = 20;

    public Jugendkonto(string kontonummer, IDatumsquelle datumsquelle, Kunde inhaber, decimal bezugslimite)
        : base(kontonummer, datumsquelle)
    {
        Inhaber = inhaber ?? throw new ArgumentNullException(nameof(inhaber));
        if (inhaber.AlterAm(datumsquelle.Heute) >= Hoechstalter)
            throw new ArgumentException($"Ein Jugendkonto kann nur von Jugendlichen unter {Hoechstalter} eröffnet werden.", nameof(inhaber));
        if (bezugslimite <= 0)
            throw new ArgumentOutOfRangeException(nameof(bezugslimite), "Bezugslimite muss grösser als 0 sein.");
        Bezugslimite = bezugslimite;
    }

    public Kunde Inhaber { get; }
    public decimal Bezugslimite { get; }

    public override decimal Habenzinssatz => Vorzugszins;

    protected override string? PruefeBezug(decimal betrag)
    {
        if (betrag > Bezugslimite)
            return $"Die Bezugslimite von {Bezugslimite} pro Bezug ist überschritten.";
        return base.PruefeBezug(betrag);
    }
}
