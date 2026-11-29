namespace Bankkonto;

/// <summary>
/// R1: tieferer Zins als Sparkonto. R2: Überzug bis Maximalbetrag.
/// R9: Dauer- und Zahlungsaufträge möglich. R11: fixe Jahresgebühr.
/// R12: 10 Zahlungsaufträge pro Jahr gratis, danach Gebühr pro Auftrag.
/// </summary>
public class Privatkonto : Konto
{
    public const decimal Zins = 0.005m;          // 0.5 %
    public const decimal Ueberzugszins = 0.08m;  // 8 %
    public const decimal Jahresgebuehr = 60m;
    public const decimal GebuehrProZahlungsauftrag = 1.50m;
    public const int GratisZahlungsauftraegeProJahr = 10;

    private readonly decimal _ueberzugslimite;

    public Privatkonto(string kontonummer, IDatumsquelle datumsquelle, decimal ueberzugslimite)
        : base(kontonummer, datumsquelle)
    {
        if (ueberzugslimite < 0)
            throw new ArgumentOutOfRangeException(nameof(ueberzugslimite), "Überzugslimite darf nicht negativ sein.");
        _ueberzugslimite = ueberzugslimite;
    }

    public override decimal Habenzinssatz => Zins;
    public override decimal Sollzinssatz => Ueberzugszins;
    public override decimal Ueberzugslimite => _ueberzugslimite;

    public int ZahlungsauftraegeImLaufendenJahr { get; private set; }

    /// <summary>Wird von der Bank nach jedem ausgeführten Zahlungsauftrag aufgerufen (R12).</summary>
    internal void ZahlungsauftragVerrechnen()
    {
        ZahlungsauftraegeImLaufendenJahr++;
        if (ZahlungsauftraegeImLaufendenJahr > GratisZahlungsauftraegeProJahr)
            GebuehrBelasten(GebuehrProZahlungsauftrag);
    }

    protected override void BeiJahresabschluss()
    {
        GebuehrBelasten(Jahresgebuehr);
        ZahlungsauftraegeImLaufendenJahr = 0;
    }
}
