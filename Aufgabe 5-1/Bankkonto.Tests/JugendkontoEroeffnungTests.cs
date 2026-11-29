namespace Bankkonto.Tests;

/// <summary>Schritt 3 (fett): R6 – Jugendkonto nur für Jugendliche unter 20.</summary>
public class JugendkontoEroeffnungTests
{
    private readonly Bank _bank = new(new DateTime(2026, 6, 15));

    [Theory]
    [InlineData("2010-01-01")] // 16 Jahre
    [InlineData("2006-06-16")] // 19, wird morgen 20 (Grenzwert)
    public void Eroeffnen_UnterZwanzig_IstMoeglich(string geburtsdatum)
    {
        // Arrange
        var kunde = new Kunde("Kim", DateTime.Parse(geburtsdatum));

        // Act
        var konto = _bank.JugendkontoEroeffnen(kunde, 200m);

        // Assert
        Assert.Same(kunde, konto.Inhaber);
    }

    [Theory]
    [InlineData("2006-06-15")] // wird heute 20 (Grenzwert)
    [InlineData("2006-06-14")] // seit gestern 20
    [InlineData("1990-03-01")]
    public void Eroeffnen_ZwanzigOderAelter_WirftException(string geburtsdatum)
    {
        // Arrange
        var kunde = new Kunde("Kim", DateTime.Parse(geburtsdatum));

        // Act & Assert
        Assert.Throws<ArgumentException>(() => _bank.JugendkontoEroeffnen(kunde, 200m));
        Assert.Empty(_bank.Konten);
    }
}
