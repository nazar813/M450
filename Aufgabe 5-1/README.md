# Aufgabe 5-1: Bankkonto II – Lösung

Solution: `Bankkonto.sln` (.NET 8, C#, xUnit)

```
dotnet test
```

## Aufbau

| Klasse | Zweck |
|---|---|
| `IKonto` | Interface aller Konten (Einzahlen, Abheben, Zinsen, Jahresabschluss) |
| `Konto` (abstrakt) | Basisklasse: Saldo, Überzugsprüfung, tägliche Zinsberechnung, Jahresabschluss |
| `Privatkonto` | Überzug bis Limite, tiefer Zins, Jahresgebühr, Gebühr ab 11. Zahlungsauftrag |
| `Sparkonto` | Kein Überzug, höherer Zins, Bezugsantrag mit 3 Monaten Frist über Limite |
| `Jugendkonto` | Nur unter 20, kein Überzug, Vorzugszins, Bezugslimite pro Bezug |
| `Bank` | Eröffnet Konten, führt Auftragsliste, hat ein **manipulierbares Datum** (`Heute`) |
| `Zahlungsauftrag` / `Dauerauftrag` | Einmalige bzw. periodische Überweisung |

Gewählte Werte (die Aufgabe gibt keine Zahlen vor):

| | Privatkonto | Sparkonto | Jugendkonto |
|---|---|---|---|
| Habenzins | 0.5 % | 1.5 % | 2.5 % (Vorzugszins) |
| Sollzins | 8 % | – | – |
| Gebühren | 60.– / Jahr, 1.50 ab 11. Zahlungsauftrag | keine | keine |

## Vorgehen (TDD, kleine Schritte)

1. **Gelb:** R2, R3, R7, R13, S2, S4 → `GrundfunktionenTests`, `UeberzugUndLimitenTests`
2. **Grün:** R10, R11 → `GebuehrenTests`
3. **Fett:** R1, R5, R6, R8, R11, R15 → `ZinsTests`, `JugendkontoEroeffnungTests`, `GebuehrenTests` (R12)
4. **Optional (\*):** R4, R9, R14, S1, S3, S5, S6 → `SparkontoBezugsfristTests`, `AuftragTests`

## Testfälle

Die Testfälle sind in **[Testfaelle.md](Testfaelle.md)** dokumentiert:
- Äquivalenzklassen und Grenzwerte pro Anforderung (unterhalb / Grenzwert / oberhalb, Auflösung 0.01 CHF bzw. 1 Tag)
- Testfallbeschreibungen T-01 bis T-22 (ID, Titel, Beschreibung, Vorbedingung, Testschritte, erwartetes Resultat)
- Zuordnung jedes Testfalls zur Testmethode

Alle Tests folgen dem Muster **Arrange / Act / Assert** und sind voneinander unabhängig.
