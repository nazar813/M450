namespace Bankkonto;

/// <summary>
/// R1: höherer Zins als Privatkonto. R3: kann nicht überzogen werden.
/// R4*: Bezüge über der Limite erst 3 Monate nach dem Bezugsantrag. R10: gebührenfrei.
/// </summary>
public class Sparkonto : Konto
{
    public const decimal Zins = 0.015m; // 1.5 %
    public const int KuendigungsfristMonate = 3;

    private readonly List<Bezugsantrag> _bezugsantraege = new();

    public Sparkonto(string kontonummer, IDatumsquelle datumsquelle, decimal bezugslimiteOhneAntrag)
        : base(kontonummer, datumsquelle)
    {
        if (bezugslimiteOhneAntrag <= 0)
            throw new ArgumentOutOfRangeException(nameof(bezugslimiteOhneAntrag), "Limite muss grösser als 0 sein.");
        BezugslimiteOhneAntrag = bezugslimiteOhneAntrag;
    }

    public override decimal Habenzinssatz => Zins;

    public decimal BezugslimiteOhneAntrag { get; }

    public IReadOnlyList<Bezugsantrag> Bezugsantraege => _bezugsantraege;

    /// <summary>R4*: Antrag für einen Bezug über der Limite stellen.</summary>
    public Bezugsantrag BezugBeantragen(decimal betrag)
    {
        if (betrag <= 0)
            throw new ArgumentOutOfRangeException(nameof(betrag), "Betrag muss grösser als 0 sein.");
        var antrag = new Bezugsantrag(betrag, Datumsquelle.Heute.Date);
        _bezugsantraege.Add(antrag);
        return antrag;
    }

    protected override string? PruefeBezug(decimal betrag)
    {
        string? grund = base.PruefeBezug(betrag);
        if (grund != null) return grund;

        if (betrag > BezugslimiteOhneAntrag && FindeFaelligenAntrag(betrag) == null)
            return $"Bezüge über {BezugslimiteOhneAntrag} sind erst {KuendigungsfristMonate} Monate nach einem Bezugsantrag möglich.";

        return null;
    }

    protected override void NachBezug(decimal betrag)
    {
        if (betrag > BezugslimiteOhneAntrag)
            _bezugsantraege.Remove(FindeFaelligenAntrag(betrag)!);
    }

    private Bezugsantrag? FindeFaelligenAntrag(decimal betrag) =>
        _bezugsantraege
            .Where(a => a.Betrag >= betrag && a.IstFaellig(Datumsquelle.Heute))
            .OrderBy(a => a.Betrag)
            .FirstOrDefault();
}

public class Bezugsantrag
{
    internal Bezugsantrag(decimal betrag, DateTime beantragtAm)
    {
        Betrag = betrag;
        BeantragtAm = beantragtAm;
    }

    public decimal Betrag { get; }
    public DateTime BeantragtAm { get; }
    public DateTime FaelligAb => BeantragtAm.AddMonths(Sparkonto.KuendigungsfristMonate);

    public bool IstFaellig(DateTime heute) => heute.Date >= FaelligAb;
}
