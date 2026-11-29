namespace Bankkonto;

public enum AuftragStatus
{
    Offen,
    Ausgefuehrt,
    Fehlgeschlagen
}

public abstract class Auftrag
{
    protected Auftrag(Privatkonto quellkonto, IKonto zielkonto, decimal betrag)
    {
        if (betrag <= 0)
            throw new ArgumentOutOfRangeException(nameof(betrag), "Betrag muss grösser als 0 sein.");
        Quellkonto = quellkonto;
        Zielkonto = zielkonto ?? throw new ArgumentNullException(nameof(zielkonto));
        Betrag = betrag;
    }

    public Privatkonto Quellkonto { get; }
    public IKonto Zielkonto { get; }
    public decimal Betrag { get; }
}

/// <summary>S1: einmaliger Auftrag zu einem gewünschten Termin.</summary>
public class Zahlungsauftrag : Auftrag
{
    internal Zahlungsauftrag(Privatkonto quellkonto, IKonto zielkonto, decimal betrag, DateTime termin)
        : base(quellkonto, zielkonto, betrag)
    {
        Termin = termin.Date;
    }

    public DateTime Termin { get; }
    public AuftragStatus Status { get; internal set; } = AuftragStatus.Offen;
}

/// <summary>S3, S5, S6: periodischer Auftrag, der deaktiviert, reaktiviert und gelöscht werden kann.</summary>
public class Dauerauftrag : Auftrag
{
    private int _anzahlAusfuehrungen;

    internal Dauerauftrag(Privatkonto quellkonto, IKonto zielkonto, decimal betrag, DateTime ersterTermin, int intervallMonate)
        : base(quellkonto, zielkonto, betrag)
    {
        if (intervallMonate < 1)
            throw new ArgumentOutOfRangeException(nameof(intervallMonate), "Intervall muss mindestens 1 Monat sein.");
        ErsterTermin = ersterTermin.Date;
        IntervallMonate = intervallMonate;
    }

    public DateTime ErsterTermin { get; }
    public int IntervallMonate { get; }
    public bool Aktiv { get; private set; } = true;

    /// <summary>Berechnet vom ersten Termin aus, damit z.B. der 31. nicht "wandert".</summary>
    public DateTime NaechsterTermin => ErsterTermin.AddMonths(_anzahlAusfuehrungen * IntervallMonate);

    public void Deaktivieren() => Aktiv = false;
    public void Reaktivieren() => Aktiv = true;

    internal void TerminWeiterschalten() => _anzahlAusfuehrungen++;
}
