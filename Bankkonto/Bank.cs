namespace Bankkonto;

/// <summary>
/// Führt die Konten und die Auftragsliste (R14*). Das aktuelle Datum kann in Tests gesetzt werden.
/// </summary>
public class Bank : IDatumsquelle
{
    private readonly List<IKonto> _konten = new();
    private readonly List<Auftrag> _auftragsliste = new();
    private int _naechsteKontonummer = 1;

    public Bank(DateTime heute)
    {
        Heute = heute.Date;
    }

    public DateTime Heute { get; set; }

    public IReadOnlyList<IKonto> Konten => _konten;
    public IReadOnlyList<Auftrag> Auftragsliste => _auftragsliste;

    // ---------- Konten eröffnen ----------

    public Privatkonto PrivatkontoEroeffnen(decimal ueberzugslimite) =>
        Registriere(new Privatkonto(NeueKontonummer(), this, ueberzugslimite));

    public Sparkonto SparkontoEroeffnen(decimal bezugslimiteOhneAntrag) =>
        Registriere(new Sparkonto(NeueKontonummer(), this, bezugslimiteOhneAntrag));

    public Jugendkonto JugendkontoEroeffnen(Kunde inhaber, decimal bezugslimite) =>
        Registriere(new Jugendkonto(NeueKontonummer(), this, inhaber, bezugslimite));

    // ---------- Aufträge (R9*, R14*) ----------

    public Zahlungsauftrag ZahlungsauftragErteilen(IKonto quellkonto, IKonto zielkonto, decimal betrag, DateTime termin)
    {
        var auftrag = new Zahlungsauftrag(AlsPrivatkonto(quellkonto, "Zahlungsaufträge"), zielkonto, betrag, termin);
        _auftragsliste.Add(auftrag);
        return auftrag;
    }

    public Dauerauftrag DauerauftragErteilen(IKonto quellkonto, IKonto zielkonto, decimal betrag, DateTime ersterTermin, int intervallMonate = 1)
    {
        var auftrag = new Dauerauftrag(AlsPrivatkonto(quellkonto, "Daueraufträge"), zielkonto, betrag, ersterTermin, intervallMonate);
        _auftragsliste.Add(auftrag);
        return auftrag;
    }

    /// <summary>S6 / AK6</summary>
    public void DauerauftragLoeschen(Dauerauftrag auftrag)
    {
        if (!_auftragsliste.Remove(auftrag))
            throw new InvalidOperationException("Der Dauerauftrag ist nicht in der Auftragsliste.");
    }

    // ---------- Tagesverarbeitung ----------

    /// <summary>
    /// R14*: fällige Aufträge ausführen. R15: Zinsen für den heutigen Tag berechnen.
    /// </summary>
    public void TagesverarbeitungDurchfuehren()
    {
        foreach (var auftrag in _auftragsliste.ToList())
        {
            switch (auftrag)
            {
                case Zahlungsauftrag z when z.Status == AuftragStatus.Offen && z.Termin <= Heute:
                    z.Status = Ueberweisen(z) ? AuftragStatus.Ausgefuehrt : AuftragStatus.Fehlgeschlagen;
                    if (z.Status == AuftragStatus.Ausgefuehrt)
                        z.Quellkonto.ZahlungsauftragVerrechnen();
                    break;

                case Dauerauftrag d:
                    // Termine während einer Deaktivierung werden übersprungen, nicht nachgeholt (S5).
                    while (d.NaechsterTermin <= Heute)
                    {
                        if (d.Aktiv)
                            Ueberweisen(d);
                        d.TerminWeiterschalten();
                    }
                    break;
            }
        }

        foreach (var konto in _konten)
            konto.ZinsenTaeglichBerechnen();
    }

    /// <summary>
    /// Verarbeitet den heutigen Tag und schaltet auf den nächsten. Beim Jahreswechsel
    /// wird der Jahresabschluss für alle Konten gemacht.
    /// </summary>
    public void NaechsterTag()
    {
        TagesverarbeitungDurchfuehren();
        var morgen = Heute.AddDays(1);
        if (morgen.Year != Heute.Year)
            JahresabschlussDurchfuehren();
        Heute = morgen;
    }

    public void JahresabschlussDurchfuehren()
    {
        foreach (var konto in _konten)
            konto.Jahresabschluss();
    }

    // ---------- Hilfsmethoden ----------

    private bool Ueberweisen(Auftrag auftrag)
    {
        if (!auftrag.Quellkonto.KannAbheben(auftrag.Betrag))
            return false;
        auftrag.Quellkonto.Abheben(auftrag.Betrag);
        auftrag.Zielkonto.Einzahlen(auftrag.Betrag);
        return true;
    }

    private static Privatkonto AlsPrivatkonto(IKonto konto, string was) =>
        konto as Privatkonto
        ?? throw new InvalidOperationException($"{was} sind nur für Privatkonten möglich.");

    private T Registriere<T>(T konto) where T : IKonto
    {
        _konten.Add(konto);
        return konto;
    }

    private string NeueKontonummer() => $"CH-450-{_naechsteKontonummer++:D4}";
}
