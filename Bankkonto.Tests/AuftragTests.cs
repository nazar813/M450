namespace Bankkonto.Tests;

/// <summary>Optional (*): R9, R14, S1, S3, S5, S6 – Zahlungs- und Daueraufträge.</summary>
public class AuftragTests
{
    private readonly Bank _bank = new(new DateTime(2026, 2, 1));
    private readonly Privatkonto _privat;
    private readonly Sparkonto _vermieter;

    public AuftragTests()
    {
        _privat = _bank.PrivatkontoEroeffnen(500m);
        _privat.Einzahlen(5000m);
        _vermieter = _bank.SparkontoEroeffnen(10000m);
    }

    private void SpringeZu(DateTime datum)
    {
        while (_bank.Heute < datum)
            _bank.NaechsterTag();
        _bank.TagesverarbeitungDurchfuehren();
    }

    // ---------- R9: nur Privatkonto ----------

    [Fact]
    public void Zahlungsauftrag_VonSparkonto_WirftException()
    {
        Assert.Throws<InvalidOperationException>(() =>
            _bank.ZahlungsauftragErteilen(_vermieter, _privat, 10m, _bank.Heute));
    }

    [Fact]
    public void Dauerauftrag_VonJugendkonto_WirftException()
    {
        var jugend = _bank.JugendkontoEroeffnen(new Kunde("Noah", new DateTime(2011, 1, 1)), 100m);

        Assert.Throws<InvalidOperationException>(() =>
            _bank.DauerauftragErteilen(jugend, _privat, 10m, _bank.Heute));
    }

    // ---------- R14 / S1 ----------

    [Fact]
    public void Zahlungsauftrag_WirdInAuftragslisteErfasst()
    {
        var auftrag = _bank.ZahlungsauftragErteilen(_privat, _vermieter, 100m, new DateTime(2026, 2, 10));

        Assert.Contains(auftrag, _bank.Auftragsliste);
        Assert.Equal(AuftragStatus.Offen, auftrag.Status);
    }

    [Fact]
    public void Zahlungsauftrag_VorTermin_WirdNichtAusgefuehrt()
    {
        var auftrag = _bank.ZahlungsauftragErteilen(_privat, _vermieter, 100m, new DateTime(2026, 2, 10));

        SpringeZu(new DateTime(2026, 2, 9));

        Assert.Equal(AuftragStatus.Offen, auftrag.Status);
        Assert.Equal(0m, _vermieter.Saldo);
    }

    // AK1
    [Fact]
    public void Zahlungsauftrag_AmTermin_WirdAufZielkontoUeberwiesen()
    {
        var auftrag = _bank.ZahlungsauftragErteilen(_privat, _vermieter, 100m, new DateTime(2026, 2, 10));

        SpringeZu(new DateTime(2026, 2, 10));

        Assert.Equal(AuftragStatus.Ausgefuehrt, auftrag.Status);
        Assert.Equal(4900m, _privat.Saldo);
        Assert.Equal(100m, _vermieter.Saldo);
    }

    [Fact]
    public void Zahlungsauftrag_WirdNurEinmalAusgefuehrt()
    {
        _bank.ZahlungsauftragErteilen(_privat, _vermieter, 100m, _bank.Heute);

        _bank.TagesverarbeitungDurchfuehren();
        _bank.TagesverarbeitungDurchfuehren();

        Assert.Equal(100m, _vermieter.Saldo);
    }

    [Fact]
    public void Zahlungsauftrag_OhneDeckung_SchlaegtFehl()
    {
        var auftrag = _bank.ZahlungsauftragErteilen(_privat, _vermieter, 6000m, _bank.Heute);

        _bank.TagesverarbeitungDurchfuehren();

        Assert.Equal(AuftragStatus.Fehlgeschlagen, auftrag.Status);
        Assert.Equal(5000m, _privat.Saldo);
        Assert.Equal(0m, _vermieter.Saldo);
    }

    // ---------- S3 ----------

    // AK32
    [Fact]
    public void Dauerauftrag_WirdMitTerminBetragUndZielkontoErfasst()
    {
        var auftrag = _bank.DauerauftragErteilen(_privat, _vermieter, 1500m, new DateTime(2026, 2, 28));

        Assert.Contains(auftrag, _bank.Auftragsliste);
        Assert.Equal(new DateTime(2026, 2, 28), auftrag.NaechsterTermin);
        Assert.Equal(1500m, auftrag.Betrag);
        Assert.Same(_vermieter, auftrag.Zielkonto);
        Assert.Equal(1, auftrag.IntervallMonate);
    }

    // AK31
    [Fact]
    public void Dauerauftrag_WirdJedenMonatTermingerechtAusgefuehrt()
    {
        _bank.DauerauftragErteilen(_privat, _vermieter, 1000m, new DateTime(2026, 2, 5));

        SpringeZu(new DateTime(2026, 2, 4));
        Assert.Equal(0m, _vermieter.Saldo);

        SpringeZu(new DateTime(2026, 2, 5));
        Assert.Equal(1000m, _vermieter.Saldo);

        SpringeZu(new DateTime(2026, 4, 5));
        Assert.Equal(3000m, _vermieter.Saldo);
        Assert.Equal(2000m, _privat.Saldo);
    }

    [Fact]
    public void Dauerauftrag_Quartalsweise()
    {
        var auftrag = _bank.DauerauftragErteilen(_privat, _vermieter, 100m, new DateTime(2026, 2, 1), intervallMonate: 3);

        SpringeZu(new DateTime(2026, 7, 31));

        Assert.Equal(200m, _vermieter.Saldo); // 1.2. und 1.5.
        Assert.Equal(new DateTime(2026, 8, 1), auftrag.NaechsterTermin);
    }

    // ---------- S5 ----------

    // AK51
    [Fact]
    public void Dauerauftrag_Deaktiviert_WirdNichtAusgefuehrt()
    {
        var auftrag = _bank.DauerauftragErteilen(_privat, _vermieter, 1000m, new DateTime(2026, 2, 5));
        auftrag.Deaktivieren();

        SpringeZu(new DateTime(2026, 3, 10));

        Assert.False(auftrag.Aktiv);
        Assert.Equal(0m, _vermieter.Saldo);
    }

    // AK52
    [Fact]
    public void Dauerauftrag_Reaktiviert_WirdWiederAusgefuehrt()
    {
        var auftrag = _bank.DauerauftragErteilen(_privat, _vermieter, 1000m, new DateTime(2026, 2, 5));
        SpringeZu(new DateTime(2026, 2, 5));       // Februar: ausgeführt
        auftrag.Deaktivieren();
        SpringeZu(new DateTime(2026, 3, 10));      // März: ausgelassen
        auftrag.Reaktivieren();

        SpringeZu(new DateTime(2026, 4, 5));       // April: wieder ausgeführt

        Assert.True(auftrag.Aktiv);
        Assert.Equal(2000m, _vermieter.Saldo);     // März wird nicht nachgeholt
    }

    // ---------- S6 ----------

    // AK6
    [Fact]
    public void Dauerauftrag_Geloescht_IstNichtMehrInListeUndWirdNichtAusgefuehrt()
    {
        var auftrag = _bank.DauerauftragErteilen(_privat, _vermieter, 1000m, new DateTime(2026, 2, 5));

        _bank.DauerauftragLoeschen(auftrag);
        SpringeZu(new DateTime(2026, 3, 10));

        Assert.DoesNotContain(auftrag, _bank.Auftragsliste);
        Assert.Equal(0m, _vermieter.Saldo);
    }

    [Fact]
    public void Dauerauftrag_ZweimalLoeschen_WirftException()
    {
        var auftrag = _bank.DauerauftragErteilen(_privat, _vermieter, 1000m, new DateTime(2026, 2, 5));
        _bank.DauerauftragLoeschen(auftrag);

        Assert.Throws<InvalidOperationException>(() => _bank.DauerauftragLoeschen(auftrag));
    }
}
