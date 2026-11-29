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

## Testfälle (Auszug, Äquivalenzklassen und Grenzwerte)

| Anforderung | Testfall | Eingabe | Erwartet |
|---|---|---|---|
| S2 / AK2 | Einzahlen gültig | 250.50 | Saldo +250.50 |
| S2 | Einzahlen ungültig | 0 / -0.01 / -100 | Exception, Saldo unverändert |
| S4 / AK4 | Abheben gültig | Saldo 300, Bezug 120 | Saldo 180 |
| R2 | Überzug genau an Limite | Saldo 100, Limite 1000, Bezug 1100 | Saldo -1000 |
| R2 | Überzug knapp über Limite | Bezug 1100.01 | Exception |
| R3 | Sparkonto überziehen | Saldo 200, Bezug 200.01 | Exception |
| R7 | Jugendkonto überziehen | Saldo 50, Bezug 50.05 | Exception |
| R13 | Bezug = Limite / Limite + 0.01 | Limite 500 | ok / Exception |
| R6 | Alter 19 (morgen 20) / genau 20 | Geburtstag ±1 Tag | ok / Exception |
| R1, R8 | Zinsvergleich | – | Privat < Spar < Jugend |
| R5 | Zins bei zwei Kunden | verschiedene Inhaber | gleicher Zins |
| R15 | Tägliche Zinsen | 36 500 auf Sparkonto | 1.50 aufgelaufen, Saldo unverändert |
| R15 | Soll und Haben getrennt | Tag 1 Guthaben, Tag 2 Überzug | beide Summen separat |
| R11 | Jahresabschluss Privatkonto | Saldo 0 | Saldo -60 |
| R10 | Jahresabschluss Spar/Jugend | Saldo 100 | Saldo 100 |
| R12 | 10. / 11. Zahlungsauftrag | 10 / 11 Aufträge | 0 / 1 Gebühr |
| R4 | Bezug über Limite | Tag des Antrags, +3 Monate −1 Tag, +3 Monate | Exception / Exception / ok |
| R9 | Auftrag ab Spar-/Jugendkonto | – | Exception |
| S1 / AK1 | Zahlungsauftrag am Termin | Termin 10.2. | am 9.2. offen, am 10.2. überwiesen |
| S3 / AK31 | Dauerauftrag monatlich | ab 5.2. | 5.2., 5.3., 5.4. ausgeführt |
| S5 / AK51, AK52 | deaktivieren / reaktivieren | März deaktiviert | März ausgelassen, April wieder ausgeführt |
| S6 / AK6 | Dauerauftrag löschen | – | nicht mehr in Liste, keine Ausführung |
