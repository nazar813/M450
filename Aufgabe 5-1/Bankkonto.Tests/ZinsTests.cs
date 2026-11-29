namespace Bankkonto.Tests;

/// <summary>Schritt 3 (fett): R1, R5, R8, R15 – Zinsen.</summary>
public class ZinsTests
{
    private readonly Bank _bank = new(new DateTime(2026, 1, 1));
    private readonly Kunde _jugendlicher = new("Lea", new DateTime(2011, 8, 15));

    // R1
    [Fact]
    public void Privatkonto_HatTieferenZinsAlsSparkonto()
    {
        // Arrange & Act
        var privat = _bank.PrivatkontoEroeffnen(0m);
        var spar = _bank.SparkontoEroeffnen(1000m);

        // Assert
        Assert.True(privat.Habenzinssatz < spar.Habenzinssatz);
    }

    // R8
    [Fact]
    public void Jugendkonto_HatVorzugszins_HoeherAlsAlleAnderen()
    {
        // Arrange & Act
        var jugend = _bank.JugendkontoEroeffnen(_jugendlicher, 100m);
        var privat = _bank.PrivatkontoEroeffnen(0m);
        var spar = _bank.SparkontoEroeffnen(1000m);

        // Assert
        Assert.True(jugend.Habenzinssatz > spar.Habenzinssatz);
        Assert.True(jugend.Habenzinssatz > privat.Habenzinssatz);
    }

    // R5
    [Fact]
    public void Zinsen_SindNichtKundenabhaengig()
    {
        // Arrange & Act
        var jung = _bank.JugendkontoEroeffnen(new Kunde("A", new DateTime(2015, 1, 1)), 100m);
        var aelter = _bank.JugendkontoEroeffnen(new Kunde("B", new DateTime(2008, 6, 1)), 900m);

        // Assert
        Assert.Equal(jung.Habenzinssatz, aelter.Habenzinssatz);
    }

    // R15: täglich berechnet, separat aufsummiert
    [Fact]
    public void Habenzins_WirdTaeglichBerechnetAberNochNichtGutgeschrieben()
    {
        // Arrange
        var spar = _bank.SparkontoEroeffnen(1000m);
        spar.Einzahlen(36500m);

        // Act
        spar.ZinsenTaeglichBerechnen();

        // Assert
        Assert.Equal(36500m * Sparkonto.Zins / 365m, spar.AufgelaufeneHabenzinsen); // = 1.50
        Assert.Equal(36500m, spar.Saldo);
    }

    [Fact]
    public void Sollzins_WirdNurBeiNegativemSaldoBerechnet_UndSeparatAufsummiert()
    {
        // Arrange
        var privat = _bank.PrivatkontoEroeffnen(5000m);
        privat.Einzahlen(3650m);

        // Act
        privat.ZinsenTaeglichBerechnen();   // Tag 1: Guthaben
        privat.Abheben(7300m);              // Saldo -3650
        privat.ZinsenTaeglichBerechnen();   // Tag 2: Überzug

        // Assert
        Assert.Equal(3650m * Privatkonto.Zins / 365m, privat.AufgelaufeneHabenzinsen);
        Assert.Equal(3650m * Privatkonto.Ueberzugszins / 365m, privat.AufgelaufeneSollzinsen);
    }

    [Fact]
    public void Saldo0_ErgibtKeineZinsen()
    {
        // Arrange
        var privat = _bank.PrivatkontoEroeffnen(1000m);

        // Act
        privat.ZinsenTaeglichBerechnen();

        // Assert
        Assert.Equal(0m, privat.AufgelaufeneHabenzinsen);
        Assert.Equal(0m, privat.AufgelaufeneSollzinsen);
    }

    [Fact]
    public void Jahresabschluss_SchreibtZinsenGerundetGutUndSetztZurueck()
    {
        // Arrange
        var jugend = _bank.JugendkontoEroeffnen(_jugendlicher, 100m);
        jugend.Einzahlen(1000m);
        for (int tag = 0; tag < 365; tag++)
            jugend.ZinsenTaeglichBerechnen();

        // Act
        jugend.Jahresabschluss();

        // Assert
        Assert.Equal(1025.00m, jugend.Saldo); // 2.5 % von 1000
        Assert.Equal(0m, jugend.AufgelaufeneHabenzinsen);
    }

    [Fact]
    public void Bank_GanzesJahr_ZinsenUndGebuehrBeimJahreswechsel()
    {
        // Arrange
        var privat = _bank.PrivatkontoEroeffnen(0m);
        privat.Einzahlen(10000m);

        // Act
        while (_bank.Heute.Year == 2026)
            _bank.NaechsterTag();

        // Assert
        // 365 Tage à 10000 * 0.5 % / 365 = 50.00 Zins, minus 60 Jahresgebühr
        Assert.Equal(new DateTime(2027, 1, 1), _bank.Heute);
        Assert.Equal(10000m + 50m - Privatkonto.Jahresgebuehr, privat.Saldo);
    }
}
