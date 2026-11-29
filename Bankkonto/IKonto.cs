namespace Bankkonto;

public interface IKonto
{
    string Kontonummer { get; }
    decimal Saldo { get; }

    /// <summary>Habenzins pro Jahr (z.B. 0.01 = 1 %). R5: nicht kundenabhängig.</summary>
    decimal Habenzinssatz { get; }

    /// <summary>Sollzins pro Jahr, nur relevant für überziehbare Konten.</summary>
    decimal Sollzinssatz { get; }

    /// <summary>R15: täglich berechnete, noch nicht gutgeschriebene Habenzinsen.</summary>
    decimal AufgelaufeneHabenzinsen { get; }

    /// <summary>R15: täglich berechnete, noch nicht belastete Sollzinsen.</summary>
    decimal AufgelaufeneSollzinsen { get; }

    /// <summary>S2 / AK2: Betrag wird direkt gutgeschrieben.</summary>
    void Einzahlen(decimal betrag);

    /// <summary>S4 / AK4: Betrag wird direkt abgebucht.</summary>
    void Abheben(decimal betrag);

    bool KannAbheben(decimal betrag);

    /// <summary>R15: Soll- und Habenzins für einen Tag berechnen und separat aufsummieren.</summary>
    void ZinsenTaeglichBerechnen();

    /// <summary>R15 / R11: Zinsen gutschreiben bzw. belasten, Gebühren verrechnen.</summary>
    void Jahresabschluss();
}
