namespace Bankkonto.Tests;

/// <summary>Schritt 1 (gelb): S2 Einzahlen, S4 Abheben.</summary>
public class GrundfunktionenTests
{
    private readonly Bank _bank = new(new DateTime(2026, 3, 1));

    public static IEnumerable<object[]> AlleKontotypen()
    {
        yield return new object[] { "Privat" };
        yield return new object[] { "Spar" };
        yield return new object[] { "Jugend" };
    }

    private IKonto Eroeffne(string typ) => typ switch
    {
        "Privat" => _bank.PrivatkontoEroeffnen(1000m),
        "Spar" => _bank.SparkontoEroeffnen(5000m),
        "Jugend" => _bank.JugendkontoEroeffnen(new Kunde("Mia", new DateTime(2012, 5, 1)), 500m),
        _ => throw new ArgumentException(typ)
    };

    [Theory]
    [MemberData(nameof(AlleKontotypen))]
    public void NeuesKonto_HatSaldoNull(string typ)
    {
        Assert.Equal(0m, Eroeffne(typ).Saldo);
    }

    // S2 / AK2
    [Theory]
    [MemberData(nameof(AlleKontotypen))]
    public void Einzahlen_BetragWirdDirektGutgeschrieben(string typ)
    {
        var konto = Eroeffne(typ);

        konto.Einzahlen(250.50m);

        Assert.Equal(250.50m, konto.Saldo);
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(-0.01)]
    [InlineData(-100.0)]
    public void Einzahlen_BetragNullOderNegativ_WirftException(double betrag)
    {
        var konto = _bank.PrivatkontoEroeffnen(1000m);

        Assert.Throws<ArgumentOutOfRangeException>(() => konto.Einzahlen((decimal)betrag));
        Assert.Equal(0m, konto.Saldo);
    }

    // S4 / AK4
    [Theory]
    [MemberData(nameof(AlleKontotypen))]
    public void Abheben_BetragWirdDirektAbgebucht(string typ)
    {
        var konto = Eroeffne(typ);
        konto.Einzahlen(300m);

        konto.Abheben(120m);

        Assert.Equal(180m, konto.Saldo);
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(-5.0)]
    public void Abheben_BetragNullOderNegativ_WirftException(double betrag)
    {
        var konto = _bank.PrivatkontoEroeffnen(1000m);
        konto.Einzahlen(100m);

        Assert.Throws<ArgumentOutOfRangeException>(() => konto.Abheben((decimal)betrag));
        Assert.Equal(100m, konto.Saldo);
    }

    [Fact]
    public void Bank_VergibtEindeutigeKontonummern()
    {
        var a = _bank.PrivatkontoEroeffnen(0m);
        var b = _bank.SparkontoEroeffnen(1000m);

        Assert.NotEqual(a.Kontonummer, b.Kontonummer);
        Assert.Equal(2, _bank.Konten.Count);
    }
}
