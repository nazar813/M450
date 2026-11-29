# Aufgabe 2-3 - Lösung

## Teil 1: Testprozess beschreiben

| Aktivität | Erklärung |
|---|---|
| **Testplanung** | Hier werden die Ziele des Tests festgelegt und der Weg dorthin bestimmt: Was wird getestet, mit welchen Methoden, mit welchen Ressourcen und bis wann? Das Ergebnis ist das Testkonzept bzw. der Testplan, inklusive Ende-Kriterien (wann ist genug getestet?). |
| **Testüberwachung & -steuerung** | Läuft während des ganzen Prozesses mit. Der tatsächliche Fortschritt wird laufend mit dem Plan verglichen, z. B. über Anzahl durchgeführter Tests oder gefundener Fehler. Bei Abweichungen werden Massnahmen ergriffen, etwa Prioritäten anpassen oder mehr Ressourcen einsetzen. |
| **Testanalyse** | Die Testbasis (Anforderungen, Spezifikationen, Code) wird untersucht, um herauszufinden, *was* getestet werden muss. Daraus entstehen die Testbedingungen. Dabei fallen oft schon Fehler oder Unklarheiten in den Anforderungen auf. |
| **Testentwurf** | Hier wird festgelegt, *wie* getestet wird. Aus den Testbedingungen werden mit Testverfahren (z. B. Äquivalenzklassen, Grenzwertanalyse) konkrete Testfälle mit Eingaben und erwarteten Ergebnissen abgeleitet. Ausserdem wird bestimmt, welche Testdaten und welche Testumgebung nötig sind. |
| **Testrealisierung** | Alles wird für die Durchführung bereitgestellt: Testdaten erstellen, Testumgebung aufsetzen, Testfälle zu Testabläufen bzw. Testsuiten zusammenstellen und gegebenenfalls automatisierte Testskripte schreiben. Am Ende ist alles startklar. |
| **Testdurchführung** | Die Tests werden manuell oder automatisiert ausgeführt, und die tatsächlichen Ergebnisse werden mit den erwarteten verglichen. Abweichungen werden analysiert und als Fehlerberichte dokumentiert. Nach einer Fehlerkorrektur folgen Fehlernachtests und Regressionstests. |
| **Testabschluss** | Am Ende eines Projekts oder Meilensteins werden die Ergebnisse in einem Testabschlussbericht zusammengefasst. Testmittel (Testfälle, Daten, Umgebung) werden archiviert, damit man sie wiederverwenden kann. Zudem wird festgehalten, was gut lief und was man beim nächsten Mal besser machen kann (Lessons Learned). |

## Teil 2: Orakel

Ein **Testorakel** ist die Quelle, mit der man bestimmt, welches Ergebnis ein Test *erwartet*. Es beantwortet die Frage: „Ist das, was das System geliefert hat, richtig?“ Ohne Orakel kann man zwar einen Test ausführen, aber nicht entscheiden, ob er bestanden ist.

Typische Orakel sind:
- die Anforderungen bzw. Spezifikation (z. B. eine User Story mit Akzeptanzkriterien)
- ein bestehendes Vorgängersystem oder ein Konkurrenzprodukt, das dasselbe tut
- eine unabhängige Berechnung (von Hand, mit Excel oder einem Taschenrechner)
- das Fachwissen einer Person (Fachexperte, Benutzer)

**Zweck:** Das Orakel liefert den Sollwert, damit Testfälle einen eindeutigen erwarteten Wert haben und Abweichungen als Fehler erkannt werden können. Wichtig: Das Orakel darf nicht der Code selbst sein, den man testet, sonst bestätigt der Test nur, was der Code ohnehin macht.

**Eigenes Beispiel (aus Aufgabe 5-1 Bankkonto):**
Zu testen ist die Zinsberechnung eines Jugendkontos mit 2.5 % Zins. Als Orakel dient eine unabhängige Berechnung in Excel: 1000 CHF × 2.5 % = 25.00 CHF Zins nach einem Jahr. Der Unit-Test erwartet daher nach 365 Tagen und dem Jahresabschluss einen Saldo von **1025.00 CHF**. Liefert das Programm z. B. 1024.97 CHF, zeigt der Vergleich mit dem Orakel einen Rundungsfehler, weil die Tageszinsen falsch aufsummiert wurden.

## Teil 3: Rückverfolgbarkeit und Reproduzierbarkeit

### Bedeutung

**Rückverfolgbarkeit (Traceability)** bedeutet, dass man jede Anforderung mit den zugehörigen Testbedingungen, Testfällen, Testergebnissen und Fehlern verknüpfen kann, und zwar in beide Richtungen.
- Man sieht, ob **jede Anforderung getestet** ist (Testabdeckung).
- Bei einer **Änderung** einer Anforderung weiss man, welche Tests angepasst oder wiederholt werden müssen (Auswirkungsanalyse).
- Bei einem fehlgeschlagenen Test sieht man sofort, **welche Anforderung betroffen** ist, und kann das Risiko einschätzen.
- Man kann gegenüber dem Auftraggeber oder für Audits **nachweisen**, was getestet wurde.

**Reproduzierbarkeit** bedeutet, dass ein Test unter gleichen Bedingungen immer zum gleichen Ergebnis führt.
- Ein gefundener Fehler kann vom Entwickler **nachgestellt** und damit behoben werden.
- Nach der Korrektur kann man mit demselben Test **nachweisen**, dass der Fehler wirklich weg ist (Fehlernachtest).
- Regressionstests sind nur aussagekräftig, wenn sie zuverlässig dasselbe tun („flaky tests“ verlieren das Vertrauen des Teams).

### Wie erreicht man das?

Rückverfolgbarkeit:
- Anforderungen, User Stories und Testfälle **eindeutig nummerieren** (z. B. R2, S4, AK31) und in den Testfällen darauf verweisen.
- Eine **Traceability-Matrix** führen (Anforderung ↔ Testfall ↔ Ergebnis ↔ Fehlerticket).
- Werkzeuge verwenden, die Verknüpfungen unterstützen (z. B. Jira/Azure DevOps mit Links zwischen Story, Test und Bug).
- Im Code: Testnamen und Kommentare mit Bezug zur Anforderung (in Aufgabe 5-1 z. B. `// AK31` über dem Test).

Reproduzierbarkeit:
- Testfälle mit **genauen Vorbedingungen, Eingaben und erwarteten Ergebnissen** dokumentieren.
- **Testdaten und Testumgebung** festhalten und versionieren (Konfiguration, Versionen, Datenbankstand).
- **Abhängigkeiten kontrollieren**, z. B. das aktuelle Datum, Zufallswerte oder externe Systeme durch steuerbare Objekte ersetzen (in Aufgabe 5-1 hat die Bank ein manipulierbares Datum).
- Tests **automatisieren** und unabhängig voneinander halten (kein Test darf vom Ergebnis eines anderen abhängen).
- Fehlerberichte mit **Schritten zum Nachstellen**, Version, Umgebung, Screenshots und Logs erfassen.
- Testcode und Anwendungscode gemeinsam in der **Versionsverwaltung** (Git) ablegen.

## Teil 4: Psychologische Effekte

### Welche psychologischen Faktoren beeinflussen das Testen?

- **Blindheit gegenüber eigenen Fehlern:** Entwickler testen ihren eigenen Code meist mit der Erwartung, dass er funktioniert, und übersehen deshalb Fehler. Darum sind unabhängige Tester wertvoll.
- **Unterschiedliche Denkweise:** Entwickler wollen etwas *bauen*, das funktioniert. Tester suchen gezielt nach Wegen, wie etwas *nicht* funktioniert. Beides ist nötig, kann aber zu Spannungen führen.
- **Fehlermeldungen als Kritik:** Ein Fehlerbericht kann sich für den Entwickler wie persönliche Kritik anfühlen. Werden Fehler vorwurfsvoll gemeldet, reagiert die andere Seite abwehrend und die Zusammenarbeit leidet.
- **Tester als „Überbringer schlechter Nachrichten“:** Tester werden manchmal als Bremser gesehen, die das Projekt verzögern, obwohl sie Kosten sparen, weil Fehler früh gefunden werden.
- **Zeitdruck:** Unter Druck wird weniger sorgfältig getestet und gefundene Fehler werden eher kleingeredet.
- **Bestätigungsfehler** (siehe unten).

Gute Zusammenarbeit entsteht, wenn Fehler **sachlich und konstruktiv** gemeldet werden (das Produkt kritisieren, nicht die Person), wenn beide Seiten das **gemeinsame Ziel** (gute Qualität) sehen und wenn man sich gegenseitig versteht und respektiert.

### Eigene Erfahrungen

> **Bitte durch deine eigenen Erfahrungen ersetzen oder anpassen.** Beispiel:

Bei der Aufgabe 2-4 (Bankkonto) habe ich meine eigenen Unit-Tests geschrieben und zuerst nur „normale“ Fälle getestet, also Einzahlen und Abheben mit sinnvollen Beträgen. Erst als ein Mitschüler meine Klasse ausprobiert hat, kam heraus, dass man auch negative Beträge einzahlen konnte. Ich war mir sicher, dass mein Code stimmt, und habe deshalb gar nicht nach solchen Fällen gesucht. Das ist genau die Blindheit gegenüber eigenen Fehlern. Ausserdem habe ich gemerkt, dass ich zuerst etwas genervt auf den Hinweis reagiert habe, obwohl er berechtigt war. Seitdem überlege ich bewusst Grenzwerte und ungültige Eingaben, bevor ich die Tests schreibe.

### Bestätigungsfehler (Confirmation Bias) in einfachen Worten

Der Bestätigungsfehler ist die Neigung, vor allem **das zu sehen und zu suchen, was man ohnehin schon glaubt**, und Hinweise, die dagegen sprechen, zu übersehen oder kleinzureden.

Beim Testen heisst das: Wer überzeugt ist, dass das Programm funktioniert, schreibt unbewusst Tests, die das bestätigen (z. B. nur gültige Eingaben), statt Tests, die das Programm wirklich herausfordern. Ein fehlgeschlagener Test wird dann schnell als „Testfehler“ oder „Umgebungsproblem“ abgetan statt als echter Fehler.

**Alltagsbeispiel:** Wer glaubt, dass Freitag der 13. ein Unglückstag ist, merkt sich jedes Missgeschick an diesem Tag und vergisst all die Freitage, an denen nichts passiert ist.

**Gegenmittel:** Systematische Testverfahren (Äquivalenzklassen, Grenzwerte, Negativtests) verwenden, Testfälle *vor* dem Code schreiben (TDD), Tests von einer anderen Person schreiben oder reviewen lassen und bewusst fragen: „Wie könnte ich das kaputt machen?“
