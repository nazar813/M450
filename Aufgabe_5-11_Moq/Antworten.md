# Aufgabe 5-11: Antworten zu den Fragen

## Teil 1: Dependency Injection

`Calculator` erhält den `IExchangeRateProvider` im Konstruktor und speichert ihn im Feld `_exchangeRateProvider`. Ab Teil 7 gibt es einen zweiten Konstruktor, der zusätzlich einen `IExpressionEvaluator` entgegennimmt. Wie in der Aufgabe vorgesehen, gibt es dafür keinen eigenen Test.

## Teil 2: Stub

`ExchangeRateStub` (Testprojekt) implementiert `IExchangeRateProvider` und liefert immer `2`.
Test: `CalculatorStubTests.Convert_10ChfToUsd_WithStub_Returns20`

## Teil 3: Warum schlägt der Test mit dem Mock fehl?

Ein Moq-Mock ist standardmässig "loose" (`MockBehavior.Default`). Für Methoden, die nicht mit `Setup()` konfiguriert wurden, liefert er den Standardwert des Rückgabetyps, also bei `double` den Wert `0`.
`GetRate()` gibt deshalb `0` zurück, `Convert(10, CHF, USD)` ergibt `10 * 0 = 0`, und der Test, der `20` erwartet, schlägt fehl.

## Teil 4: Welche der beiden Setup-Zeilen ist falsch?

```csharp
exProvider.Setup(m => m.GetRate(Currency.USD, Currency.CHF)).Returns(2); // falsch
exProvider.Setup(m => m.GetRate(Currency.CHF, Currency.USD)).Returns(2); // richtig
```

Moq macht **Argument Matching**: Ein Setup gilt nur für Aufrufe mit genau diesen Argumenten.
Der Test rechnet CHF → USD, also ruft der Calculator `GetRate(CHF, USD)` auf. Nur die zweite Zeile passt.

Die erste Zeile (`USD → CHF`) ist aus zwei Gründen falsch:
1. Sie wird im Test **nie verwendet**. Löscht man sie, läuft der Test immer noch durch. Sie ist also toter Testcode und täuscht vor, dass sie etwas bewirkt.
2. Sie ist **fachlich widersprüchlich**: Wenn 1 CHF = 2 USD, dann ist 1 USD = 0.5 CHF und nicht 2.

Mit `VerifyNoOtherCalls()` bzw. `MockBehavior.Strict` würde man übrigens sofort sehen, welcher Aufruf tatsächlich passiert.

## Teil 5: Umrechnung in beide Richtungen

Verwendete Kurse: 1 CHF = 1.25 USD, 1 USD = 0.80 CHF (zueinander invers).
Tests in `CalculatorConvertMoqTests`:
- `Convert_10ChfToUsd_Returns12_5`
- `Convert_10UsdToChf_Returns8`
- `Convert_ChfToUsdAndBack_ReturnsOriginalAmount`
- `Convert_SameCurrency_ReturnsAmountWithoutAskingProvider`

## Teil 6: Verifikation

**Mechanismus:** Moq zeichnet jeden Aufruf auf dem Mock auf. In der Assert-Phase prüft man mit

```csharp
exProvider.Verify(m => m.GetRate(Currency.CHF, Currency.USD), Times.Once);
exProvider.VerifyNoOtherCalls();
```

ob ein bestimmter Aufruf mit bestimmten Argumenten so oft stattgefunden hat wie erwartet (`Times.Once`, `Times.Never`, `Times.Exactly(n)`, `Times.AtLeastOnce` …).

**Manipulation zum Test der Verifikation:** z. B. den Kurs in `Convert()` zweimal abfragen:

```csharp
double rate = _exchangeRateProvider.GetRate(from, to);
rate = _exchangeRateProvider.GetRate(from, to); // absichtlich doppelt
```

Das Ergebnis bleibt `12.5`, der normale Assert merkt also nichts. Die Verifikation schlägt aber fehl (`Expected invocation on the mock once, but was 2 times`). Genauso, wenn man die Währungen vertauscht (`GetRate(to, from)`). Die Verifikation funktioniert also.

**Rolle von `VerifyNoOtherCalls()`:**
- Prüft, dass auf dem Mock **keine weiteren Aufrufe** stattgefunden haben als die, die vorher mit `Verify()` geprüft wurden.
- **Warum wichtig:** Aufrufe an externe Dienste können teuer sein (REST-API, Kosten pro Abfrage, Rate-Limits) oder Seiteneffekte haben. Unerwartete Zusatzaufrufe sind ein Fehler, auch wenn das Ergebnis stimmt. Beispiel: Bei gleicher Währung soll der Provider gar nicht angefragt werden.
- **Platzierung:** Immer am Ende der Assert-Phase, nach allen `Verify()`-Aufrufen, weil es nur die *bisher nicht verifizierten* Aufrufe beanstandet. Sinnvoll in Tests, die das Interaktionsverhalten genau festlegen. Nicht in jedem Test: Sonst werden die Tests sehr starr und brechen bei jedem harmlosen Refactoring. Alternativ kann man es zentral in einer `[TestCleanup]`-Methode aufrufen, wenn alle Tests einer Klasse das gleiche strikte Verhalten prüfen sollen.

## Teil 7: Argument Matching

`CalculatorEvalTests`:
- Variante 1: `It.IsRegex(pattern)` im Setup von `ExpressionValidate()`. Davor ein allgemeiner Setup mit `It.IsAny<string>()` → `false`. Wichtig: Bei mehreren passenden Setups gewinnt der **zuletzt** definierte, deshalb kommt der Regex-Setup nach dem allgemeinen.
- Variante 2: Lambda in `Returns((string expr) => Regex.IsMatch(expr, pattern))`.
- `InvalidArgumentException` gibt es in .NET nicht. Sie ist deshalb im Projekt als eigene Klasse (abgeleitet von `ArgumentException`) angelegt.

## Teil 8: Sequenzen

`CalculatorCollectDataTests`:
- **`SetupSequence()`** legt eine Folge von Rückgabewerten fest (`.Returns(true).Returns(true).Returns(false)`). Einschränkung: Der `out`-Wert ist dabei fix (der Wert der Variablen zum Zeitpunkt des Setups).
- Für unterschiedliche `out`-Werte pro Aufruf: eigener Delegate-Typ (`delegate bool GetValueReturns(out int value)`) und `out It.Ref<int>.IsAny` im Setup. Die Werte kommen aus einer `Queue<int>`.
- Testfälle: keine Daten, ein Wert, mehrere Werte, negative Werte, Werte nahe `int.MaxValue` (Overflow), `null`-Argument, Open/Close wird nicht aufgerufen.
- **Designentscheid:** `CollectDataFrom()` öffnet und schliesst den DataService nicht, weil die Methode keinen Pfad kennt. Der Aufrufer übergibt einen bereits geöffneten Dienst.
