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
        // Act (Arrange im Konstruktor)
        _spar.Abheben(5000m);

        // Assert
        Assert.Equal(15000m, _spar.Saldo);
    }

    [Fact]
    public void BezugUeberLimite_OhneAntrag_WirftException()
    {
        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => _spar.Abheben(5000.01m));
    }

    [Theory]
    [InlineData("2026-01-15")] // am Tag des Antrags
    [InlineData("2026-04-14")] // ein Tag vor Ablauf (Grenzwert)
    public void BezugUeberLimite_VorAblaufDerFrist_WirftException(string datum)
    {
        // Arrange
        _spar.BezugBeantragen(8000m);
        _bank.Heute = DateTime.Parse(datum);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => _spar.Abheben(8000m));
        Assert.Equal(20000m, _spar.Saldo);
    }

    [Theory]
    [InlineData("2026-04-15")] // genau 3 Monate (Grenzwert)
    [InlineData("2026-04-16")] // einen Tag nach Ablauf
    [InlineData("2026-09-01")]
    public void BezugUeberLimite_NachAblaufDerFrist_IstMoeglich(string datum)
    {
        // Arrange
        _spar.BezugBeantragen(8000m);
        _bank.Heute = DateTime.Parse(datum);

        // Act
        _spar.Abheben(8000m);

        // Assert
        Assert.Equal(12000m, _spar.Saldo);
        Assert.Empty(_spar.Bezugsantraege); // Antrag ist verbraucht
    }

    [Fact]
    public void BezugGroesserAlsBeantragt_WirftException()
    {
        // Arrange
        _spar.BezugBeantragen(8000m);
        _bank.Heute = new DateTime(2026, 5, 1);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => _spar.Abheben(9000m));
    }

    [Fact]
    public void Antrag_KannNurEinmalVerwendetWerden()
    {
        // Arrange
        _spar.BezugBeantragen(6000m);
        _bank.Heute = new DateTime(2026, 5, 1);
        _spar.Abheben(6000m);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => _spar.Abheben(6000m));
    }

    [Fact]
    public void AuchMitAntrag_KeinUeberzug()
    {
        // Arrange
        _spar.BezugBeantragen(25000m);
        _bank.Heute = new DateTime(2026, 5, 1);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => _spar.Abheben(25000m));
    }
}
