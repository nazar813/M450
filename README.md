# Aufgabe 5-12: Gleichartige Tests zusammenfassen

Ausgangspunkt ist die Lösung von Aufgabe 5-11. Der Produktivcode (`Calculator`) ist unverändert. Überarbeitet wurde nur die Testsuite.

## Was wurde zusammengefasst?

| Testklasse | Vorher (5-11) | Nachher (5-12) | Mechanismus |
|---|---|---|---|
| `CalculatorArithmeticTests` | 10 Einzeltests (Add, Subtract, Multiply, Divide, Division durch 0) | 5 parametrische Tests mit 22 Fällen | `[DataRow]` |
| `CalculatorConvertMoqTests` | 5 Einzeltests (Kurs 2, CHF→USD, USD→CHF, Betrag 0 …) | 1 parametrischer Test für verschiedene Währungen + 1 für gleiche Währung | `[DataRow]` mit Enum-Werten |
| `CalculatorEvalTests` | je ein Test für gültig / ungültig | 1 Test für gültige, 1 für ungültige Ausdrücke (8 Fälle) | `[DataRow]` |
| `CalculatorCollectDataTests` | 5 Einzeltests (leer, ein Wert, mehrere, negativ, Overflow) | 1 parametrischer Test mit 7 Datensätzen | `[DynamicData]` |

Dadurch sind auch mehr Grenzwerte dazugekommen (z. B. `int.MinValue`, 1 Rappen, Leerzeichen am Ende, negative Zahl im Ausdruck), weil ein zusätzlicher Fall nur noch eine Zeile kostet.

## Warum `[DataRow]` und `[DynamicData]`?

- **`[DataRow]`** für einfache Werte (Zahlen, Strings, Enums). Die Testfälle stehen direkt über der Methode und sind gut lesbar. Mit `DisplayName` sieht man im Test-Explorer sofort, welcher Fall fehlschlägt.
- **`[DynamicData]`** für Arrays bzw. komplexere Daten (Werte-Liste + erwartete Summe + erwartete Anzahl Aufrufe). In Attributen werden Arrays schnell unübersichtlich, eine Property mit `IEnumerable<object[]>` ist sauberer.

## Was wurde bewusst *nicht* zusammengefasst?

Ein parametrischer Test lohnt sich nur, wenn der **Ablauf** gleich ist und sich nur die Daten unterscheiden. Diese Tests bleiben einzeln:

- `Convert_ChfToUsdAndBack_ReturnsOriginalAmount`: zwei Umrechnungen hintereinander, anderer Ablauf.
- `CollectDataFrom_WithSetupSequence_ReturnsSum`: anderer Arrange-Teil (`SetupSequence`), dient zur Demonstration.
- `Eval_WithoutEvaluator_…`, `CollectDataFrom_Null_…`: einmalige Fehlerfälle.
- `CalculatorStubTests`: Stub-Test aus 5-11 Teil 2, bleibt als Dokumentation.

Würde man auch diese Tests mit `if`-Verzweigungen in einen parametrischen Test zwingen, wäre der Test schwerer zu lesen als vorher. Das widerspricht dem Ziel, die Pflege zu vereinfachen.
