namespace Bankkonto.Tests;

/// <summary>Optional (*): R4 – Bezug über Limite erst 3 Monate nach Bezugsantrag.</summary>
public class SparkontoBezugsfristTests
{
    private readonly Bank _bank = new(new DateTime(2026, 1, 15));
    private readonly Sparkonto _spar;

    public SparkontoBezugsfristTests()
    {
        _spar = _bank.SparkontoEroeffnen(5000m);
        _spar.Einzahlen(20000m);
    }

    [Fact]
    public void BezugBisLimite_OhneAntragMoeglich()
    {
        _spar.Abheben(5000m);

        Assert.Equal(15000m, _spar.Saldo);
    }

    [Fact]
    public void BezugUeberLimite_OhneAntrag_WirftException()
    {
        Assert.Throws<InvalidOperationException>(() => _spar.Abheben(5000.01m));
    }

    [Theory]
    [InlineData("2026-01-15")] // am Tag des Antrags
    [InlineData("2026-04-14")] // ein Tag vor Ablauf (Grenzwert)
    public void BezugUeberLimite_VorAblaufDerFrist_WirftException(string datum)
    {
        _spar.BezugBeantragen(8000m);
        _bank.Heute = DateTime.Parse(datum);

        Assert.Throws<InvalidOperationException>(() => _spar.Abheben(8000m));
        Assert.Equal(20000m, _spar.Saldo);
    }

    [Theory]
    [InlineData("2026-04-15")] // genau 3 Monate (Grenzwert)
    [InlineData("2026-09-01")]
    public void BezugUeberLimite_NachAblaufDerFrist_IstMoeglich(string datum)
    {
        _spar.BezugBeantragen(8000m);
        _bank.Heute = DateTime.Parse(datum);

        _spar.Abheben(8000m);

        Assert.Equal(12000m, _spar.Saldo);
        Assert.Empty(_spar.Bezugsantraege); // Antrag ist verbraucht
    }

    [Fact]
    public void BezugGroesserAlsBeantragt_WirftException()
    {
        _spar.BezugBeantragen(8000m);
        _bank.Heute = new DateTime(2026, 5, 1);

        Assert.Throws<InvalidOperationException>(() => _spar.Abheben(9000m));
    }

    [Fact]
    public void Antrag_KannNurEinmalVerwendetWerden()
    {
        _spar.BezugBeantragen(6000m);
        _bank.Heute = new DateTime(2026, 5, 1);
        _spar.Abheben(6000m);

        Assert.Throws<InvalidOperationException>(() => _spar.Abheben(6000m));
    }

    [Fact]
    public void AuchMitAntrag_KeinUeberzug()
    {
        _spar.BezugBeantragen(25000m);
        _bank.Heute = new DateTime(2026, 5, 1);

        Assert.Throws<InvalidOperationException>(() => _spar.Abheben(25000m));
    }
}
