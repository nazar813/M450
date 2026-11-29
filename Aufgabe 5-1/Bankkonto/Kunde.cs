namespace Bankkonto;

public class Kunde
{
    public Kunde(string name, DateTime geburtsdatum)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name darf nicht leer sein.", nameof(name));
        Name = name;
        Geburtsdatum = geburtsdatum.Date;
    }

    public string Name { get; }
    public DateTime Geburtsdatum { get; }

    public int AlterAm(DateTime stichtag)
    {
        int alter = stichtag.Year - Geburtsdatum.Year;
        if (stichtag.Date < Geburtsdatum.AddYears(alter)) alter--;
        return alter;
    }
}
