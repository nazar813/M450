namespace Bankkonto.Tests;

/// <summary>Schritt 2 (grün): R10, R11 – Gebühren. Dazu R12 (Zahlungsaufträge).</summary>
public class GebuehrenTests
{
    private readonly Bank _bank = new(new DateTime(2026, 3, 1));

    // R11
    [Fact]
    public void Privatkonto_Jahresabschluss_BelastetFixeJahresgebuehr()
    {
        // Arrange
        var konto = _bank.PrivatkontoEroeffnen(0m);

        // Act
        konto.Jahresabschluss();

        // Assert
        Assert.Equal(-Privatkonto.Jahresgebuehr, konto.Saldo);
    }

    [Fact]
    public void Privatkonto_Jahresgebuehr_WirdAuchUeberDieLimiteBelastet()
    {
        // Arrange
        var konto = _bank.PrivatkontoEroeffnen(0m);

        // Act
        konto.Jahresabschluss();

        // Assert
        Assert.True(konto.Saldo < -konto.Ueberzugslimite);
    }

    [Fact]
    public void Privatkonto_Jahresgebuehr_NurBeimJahresabschluss()
    {
        // Arrange
        var konto = _bank.PrivatkontoEroeffnen(0m);
        konto.Einzahlen(500m);

        // Act
        konto.Abheben(100m);

        // Assert
        Assert.Equal(400m, konto.Saldo);
    }

    // R10
    [Fact]
    public void Sparkonto_Jahresabschluss_KeineGebuehr()
    {
        // Arrange
        var konto = _bank.SparkontoEroeffnen(5000m);
        konto.Einzahlen(100m);

        // Act
        konto.Jahresabschluss();

        // Assert
        Assert.Equal(100m, konto.Saldo);
    }

    [Fact]
    public void Jugendkonto_Jahresabschluss_KeineGebuehr()
    {
        // Arrange
        var konto = _bank.JugendkontoEroeffnen(new Kunde("Tim", new DateTime(2010, 1, 1)), 300m);
        konto.Einzahlen(100m);

        // Act
        konto.Jahresabschluss();

        // Assert
        Assert.Equal(100m, konto.Saldo);
    }

    // R12: 10 Zahlungsaufträge gratis, danach Gebühr pro Auftrag
    [Theory]
    [InlineData(1, 0)]
    [InlineData(9, 0)]    // knapp unter der Grenze
    [InlineData(10, 0)]   // Grenzwert: letzter Gratis-Auftrag
    [InlineData(11, 1)]   // Grenzwert: erster kostenpflichtiger
    [InlineData(15, 5)]
    public void Privatkonto_Zahlungsauftraege_AbDemElftenKostenpflichtig(int anzahl, int kostenpflichtige)
    {
        var quelle = _bank.PrivatkontoEroeffnen(0m);
        var ziel = _bank.SparkontoEroeffnen(5000m);
        quelle.Einzahlen(1000m);

        for (int i = 0; i < anzahl; i++)
            _bank.ZahlungsauftragErteilen(quelle, ziel, 10m, _bank.Heute);
        _bank.TagesverarbeitungDurchfuehren();

        decimal erwartet = 1000m - anzahl * 10m - kostenpflichtige * Privatkonto.GebuehrProZahlungsauftrag;
        Assert.Equal(erwartet, quelle.Saldo);
        Assert.Equal(anzahl, quelle.ZahlungsauftraegeImLaufendenJahr);
    }

    [Fact]
    public void Privatkonto_ZaehlerFuerZahlungsauftraege_WirdBeimJahresabschlussZurueckgesetzt()
    {
        // Arrange
        var quelle = _bank.PrivatkontoEroeffnen(0m);
        var ziel = _bank.SparkontoEroeffnen(5000m);
        quelle.Einzahlen(1000m);
        for (int i = 0; i < 12; i++)
            _bank.ZahlungsauftragErteilen(quelle, ziel, 1m, _bank.Heute);
        _bank.TagesverarbeitungDurchfuehren();

        // Act
        quelle.Jahresabschluss();

        // Assert
        Assert.Equal(0, quelle.ZahlungsauftraegeImLaufendenJahr);
    }
}
