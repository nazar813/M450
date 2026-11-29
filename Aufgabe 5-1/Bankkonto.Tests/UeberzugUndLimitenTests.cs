namespace Bankkonto.Tests;

/// <summary>Schritt 1 (gelb): R2, R3, R7, R13 – Überzug und Bezugslimiten.</summary>
public class UeberzugUndLimitenTests
{
    private readonly Bank _bank = new(new DateTime(2026, 3, 1));
    private readonly Kunde _jugendlicher = new("Mia", new DateTime(2012, 5, 1));

    // ---------- R2: Privatkonto bis Maximalbetrag überziehbar ----------
    // Äquivalenzklassen / Grenzwerte bei Saldo 100, Limite 1000 → max. Bezug 1100

    [Theory]
    [InlineData(99.99, 0.01)]     // knapp unter Saldo
    [InlineData(100.0, 0.0)]      // genau Saldo (Grenzwert)
    [InlineData(100.01, -0.01)]   // knapp im Überzug
    [InlineData(600.0, -500.0)]   // Repräsentant im Überzug
    [InlineData(1099.99, -999.99)]// knapp unter der Limite
    [InlineData(1100.0, -1000.0)] // genau an der Limite (Grenzwert)
    public void Privatkonto_UeberziehenBisLimite_IstErlaubt(double betrag, double erwarteterSaldo)
    {
        // Arrange
        var konto = _bank.PrivatkontoEroeffnen(1000m);
        konto.Einzahlen(100m);

        // Act
        konto.Abheben((decimal)betrag);

        // Assert
        Assert.Equal((decimal)erwarteterSaldo, konto.Saldo);
    }

    [Theory]
    [InlineData(1100.01)] // knapp über der Limite (Grenzwert)
    [InlineData(5000.0)]
    public void Privatkonto_UeberLimite_WirftExceptionUndSaldoBleibt(double betrag)
    {
        // Arrange
        var konto = _bank.PrivatkontoEroeffnen(1000m);
        konto.Einzahlen(100m);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => konto.Abheben((decimal)betrag));
        Assert.Equal(100m, konto.Saldo);
    }

    [Fact]
    public void Privatkonto_NegativeUeberzugslimite_WirftException()
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => _bank.PrivatkontoEroeffnen(-1m));
    }

    // ---------- R3: Sparkonto nicht überziehbar ----------

    [Theory]
    [InlineData(199.99, 0.01)] // knapp unter Saldo
    [InlineData(200.0, 0.0)]   // ganzer Saldo (Grenzwert)
    public void Sparkonto_BezugBisSaldo_IstErlaubt(double betrag, double erwarteterSaldo)
    {
        // Arrange
        var konto = _bank.SparkontoEroeffnen(5000m);
        konto.Einzahlen(200m);

        // Act
        konto.Abheben((decimal)betrag);

        // Assert
        Assert.Equal((decimal)erwarteterSaldo, konto.Saldo);
    }

    [Fact]
    public void Sparkonto_Ueberziehen_WirftException()
    {
        // Arrange
        var konto = _bank.SparkontoEroeffnen(5000m);
        konto.Einzahlen(200m);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => konto.Abheben(200.01m));
        Assert.Equal(200m, konto.Saldo);
    }

    // ---------- R7: Jugendkonto nicht überziehbar ----------

    [Fact]
    public void Jugendkonto_Ueberziehen_WirftException()
    {
        // Arrange
        var konto = _bank.JugendkontoEroeffnen(_jugendlicher, 500m);
        konto.Einzahlen(50m);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => konto.Abheben(50.05m));
        Assert.Equal(50m, konto.Saldo);
    }

    // ---------- R13: Jugendkonto Bezugslimite pro Bezug ----------

    [Theory]
    [InlineData(499.99)]
    [InlineData(500.0)] // genau Limite
    public void Jugendkonto_BezugBisLimite_IstErlaubt(double betrag)
    {
        // Arrange
        var konto = _bank.JugendkontoEroeffnen(_jugendlicher, 500m);
        konto.Einzahlen(2000m);

        // Act
        konto.Abheben((decimal)betrag);

        // Assert
        Assert.Equal(2000m - (decimal)betrag, konto.Saldo);
    }

    [Fact]
    public void Jugendkonto_BezugUeberLimite_WirftExceptionAuchBeiGenugGuthaben()
    {
        // Arrange
        var konto = _bank.JugendkontoEroeffnen(_jugendlicher, 500m);
        konto.Einzahlen(2000m);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => konto.Abheben(500.01m));
        Assert.Equal(2000m, konto.Saldo);
    }

    [Fact]
    public void Jugendkonto_LimiteGiltProBezug_MehrereBezuegeMoeglich()
    {
        // Arrange
        var konto = _bank.JugendkontoEroeffnen(_jugendlicher, 500m);
        konto.Einzahlen(2000m);

        // Act
        konto.Abheben(500m);
        konto.Abheben(500m);

        // Assert
        Assert.Equal(1000m, konto.Saldo);
    }

    [Fact]
    public void KannAbheben_GibtErgebnisOhneSaldoZuVeraendern()
    {
        // Arrange
        var konto = _bank.SparkontoEroeffnen(5000m);
        konto.Einzahlen(100m);

        // Act & Assert
        Assert.True(konto.KannAbheben(100m));
        Assert.False(konto.KannAbheben(100.01m));
        Assert.False(konto.KannAbheben(0m));
        Assert.Equal(100m, konto.Saldo);
    }
}
