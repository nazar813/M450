# Aufgabe 5-1: Bankkonto II – Testfälle

Die Testfälle wurden systematisch mit **Äquivalenzklassenbildung** und **Grenzwertanalyse** ermittelt.
Pro Grenze wird ein Wert *unterhalb*, der *Grenzwert* selbst und ein Wert *oberhalb* getestet. Überschneidende Grenzwerte werden nur einmal getestet, und zwar in der gültigen Klasse.

**Auflösung:** Beträge in CHF auf 1 Rappen (0.01), Datum auf 1 Tag, Anzahl auf 1 Stück.

Alle Tests sind nach dem Muster **Arrange → Act → Assert** (Vorbereitung → Stimulation → Bewertung) aufgebaut und voneinander unabhängig. Jeder Test erstellt seine eigene `Bank` mit einem festen Datum.

---

## 1. Äquivalenzklassen und Grenzwerte

✔ = gültig, ✘ = ungültig (Exception erwartet)

### 1.1 Einzahlen (S2, alle Kontotypen)

| Gültig | AK | Bereich | Grenzwerte | Repräsentant |
|:-:|:-:|---|---|---|
| ✘ | 1 | ]−∞, 0] | −0.01, 0 | −100 |
| ✔ | 2 | [0.01, +∞[ | 0.01 | 250.50 / 500 |

### 1.2 Abheben Privatkonto (R2) – Saldo 100, Überzugslimite 1 000

| Gültig | AK | Bereich | Grenzwerte | Repräsentant |
|:-:|:-:|---|---|---|
| ✘ | 1 | ]−∞, 0] | 0 | −5 |
| ✔ | 2 | [0.01, 100] (ohne Überzug) | 99.99, 100 | 99.99 |
| ✔ | 3 | ]100, 1 100] (im Überzug) | 100.01, 1 099.99, 1 100 | 600 |
| ✘ | 4 | ]1 100, +∞[ | 1 100.01 | 5 000 |

### 1.3 Abheben Sparkonto (R3) – Saldo 200

| Gültig | AK | Bereich | Grenzwerte | Repräsentant |
|:-:|:-:|---|---|---|
| ✔ | 1 | [0.01, 200] | 199.99, 200 | 199.99 |
| ✘ | 2 | ]200, +∞[ | 200.01 | – |

### 1.4 Bezug Sparkonto über Limite (R4\*) – Saldo 20 000, Limite ohne Antrag 5 000

Betrag:

| Gültig | AK | Bereich | Grenzwerte | Repräsentant |
|:-:|:-:|---|---|---|
| ✔ | 1 | [0.01, 5 000] (ohne Antrag) | 5 000 | 5 000 |
| ✘ | 2 | ]5 000, +∞[ ohne fälligen Antrag | 5 000.01 | 8 000 |

Datum des Bezugs (Antrag über 8 000 am 15.01.2026):

| Gültig | AK | Bereich | Grenzwerte | Repräsentant |
|:-:|:-:|---|---|---|
| ✘ | 1 | [15.01.2026, 15.04.2026[ (Frist läuft) | 15.01., 14.04. | 15.01. |
| ✔ | 2 | [15.04.2026, +∞[ (Frist abgelaufen) | 15.04., 16.04. | 01.09. |

### 1.5 Abheben Jugendkonto (R7, R13) – Bezugslimite 500

| Gültig | AK | Bereich | Grenzwerte | Repräsentant |
|:-:|:-:|---|---|---|
| ✔ | 1 | [0.01, 500] (Saldo 2 000) | 499.99, 500 | 499.99 |
| ✘ | 2 | ]500, +∞[ (Limite überschritten) | 500.01 | – |
| ✘ | 3 | Bezug > Saldo (Saldo 50) | 50.05 | – |

### 1.6 Alter bei Eröffnung Jugendkonto (R6) – Stichtag 15.06.2026

| Gültig | AK | Bereich | Grenzwerte (Geburtsdatum) | Repräsentant |
|:-:|:-:|---|---|---|
| ✔ | 1 | Alter < 20 | 16.06.2006 (19, morgen 20) | 01.01.2010 (16) |
| ✘ | 2 | Alter ≥ 20 | 15.06.2006 (heute 20), 14.06.2006 | 01.03.1990 |

### 1.7 Anzahl Zahlungsaufträge pro Jahr (R12)

| Gültig | AK | Bereich | Grenzwerte | Repräsentant |
|:-:|:-:|---|---|---|
| ✔ | 1 | [1, 10] gratis | 9, 10 | 1 |
| ✔ | 2 | [11, +∞[ mit Gebühr | 11 | 15 |

### 1.8 Ausführung Dauerauftrag (S3, AK31) – erster Termin 05.02.2026, monatlich

| AK | Bereich | Grenzwerte | Erwartet beim Zielkonto |
|:-:|---|---|---|
| 1 | vor erstem Termin | 04.02. | 0 |
| 2 | erster Termin bis Tag vor zweitem | 05.02., 04.03. | 1 000 |
| 3 | ab zweitem Termin | 05.03. | 2 000 |
| 4 | ab drittem Termin | 05.04. | 3 000 |

---

## 2. Übersicht Testfälle

| ID | Titel | Anforderung | Testklasse.Testmethode |
|---|---|---|---|
| T-01 | Einzahlen wird gutgeschrieben | S2 / AK2 | `GrundfunktionenTests.Einzahlen_*` |
| T-02 | Ungültiger Betrag beim Einzahlen | S2 | `GrundfunktionenTests.Einzahlen_BetragNullOderNegativ_WirftException` |
| T-03 | Abheben wird abgebucht | S4 / AK4 | `GrundfunktionenTests.Abheben_BetragWirdDirektAbgebucht` |
| T-04 | Privatkonto bis Limite überziehen | R2 | `UeberzugUndLimitenTests.Privatkonto_UeberziehenBisLimite_IstErlaubt` |
| T-05 | Privatkonto über Limite überziehen | R2 | `UeberzugUndLimitenTests.Privatkonto_UeberLimite_WirftExceptionUndSaldoBleibt` |
| T-06 | Sparkonto nicht überziehbar | R3 | `UeberzugUndLimitenTests.Sparkonto_*` |
| T-07 | Jugendkonto nicht überziehbar | R7 | `UeberzugUndLimitenTests.Jugendkonto_Ueberziehen_WirftException` |
| T-08 | Bezugslimite Jugendkonto | R13 | `UeberzugUndLimitenTests.Jugendkonto_Bezug*` |
| T-09 | Jahresgebühr Privatkonto | R11 | `GebuehrenTests.Privatkonto_Jahresabschluss_BelastetFixeJahresgebuehr` |
| T-10 | Spar- und Jugendkonto gebührenfrei | R10 | `GebuehrenTests.Sparkonto_*`, `GebuehrenTests.Jugendkonto_*` |
| T-11 | Gebühr ab 11. Zahlungsauftrag | R12 | `GebuehrenTests.Privatkonto_Zahlungsauftraege_AbDemElftenKostenpflichtig` |
| T-12 | Zinsvergleich der Kontotypen | R1, R8 | `ZinsTests.Privatkonto_HatTieferenZins*`, `ZinsTests.Jugendkonto_HatVorzugszins*` |
| T-13 | Zins nicht kundenabhängig | R5 | `ZinsTests.Zinsen_SindNichtKundenabhaengig` |
| T-14 | Zinsen täglich, separat aufsummiert | R15 | `ZinsTests.Habenzins_*`, `ZinsTests.Sollzins_*` |
| T-15 | Zinsen beim Jahresabschluss gutschreiben | R15 | `ZinsTests.Jahresabschluss_*`, `ZinsTests.Bank_GanzesJahr_*` |
| T-16 | Jugendkonto nur unter 20 | R6 | `JugendkontoEroeffnungTests.*` |
| T-17 | Bezug über Limite erst nach 3 Monaten | R4\* | `SparkontoBezugsfristTests.*` |
| T-18 | Aufträge nur ab Privatkonto | R9\* | `AuftragTests.Zahlungsauftrag_VonSparkonto_*`, `AuftragTests.Dauerauftrag_VonJugendkonto_*` |
| T-19 | Zahlungsauftrag am Termin ausführen | S1 / AK1, R14\* | `AuftragTests.Zahlungsauftrag_*` |
| T-20 | Dauerauftrag monatlich ausführen | S3 / AK31, AK32 | `AuftragTests.Dauerauftrag_WirdJedenMonat*`, `AuftragTests.Dauerauftrag_WirdMitTermin*` |
| T-21 | Dauerauftrag deaktivieren / reaktivieren | S5 / AK51, AK52 | `AuftragTests.Dauerauftrag_Deaktiviert_*`, `AuftragTests.Dauerauftrag_Reaktiviert_*` |
| T-22 | Dauerauftrag löschen | S6 / AK6 | `AuftragTests.Dauerauftrag_Geloescht_*` |

---

## 3. Testfallbeschreibungen

### T-01
| | |
|---|---|
| **Testfall ID** | T-01 |
| **Titel** | Einzahlen wird direkt gutgeschrieben |
| **Beschreibung** | Sicherstellen, dass ein gültiger Betrag auf jedem Kontotyp sofort gutgeschrieben wird (S2 / AK2). |
| **Vorbedingung** | • Neues Privat-, Spar- oder Jugendkonto mit Saldo 0 CHF |
| **Testschritte** | 1. Zahle 250.50 CHF ein (zusätzlich: 0.01 CHF und 500 CHF) |
| **Erwartetes Resultat** | Saldo entspricht dem eingezahlten Betrag. |

### T-02
| | |
|---|---|
| **Testfall ID** | T-02 |
| **Titel** | Ungültiger Betrag beim Einzahlen wird abgelehnt |
| **Beschreibung** | Beträge von 0 oder kleiner dürfen nicht eingezahlt werden. |
| **Vorbedingung** | • Privatkonto mit Saldo 0 CHF |
| **Testschritte** | 1. Zahle 0 / −0.01 / −100 CHF ein |
| **Erwartetes Resultat** | `ArgumentOutOfRangeException`, Saldo bleibt 0 CHF. |

### T-03
| | |
|---|---|
| **Testfall ID** | T-03 |
| **Titel** | Abheben wird direkt abgebucht |
| **Beschreibung** | Ein gedeckter Bezug wird sofort vom Konto abgebucht (S4 / AK4). |
| **Vorbedingung** | • Privat-, Spar- oder Jugendkonto mit Saldo 300 CHF |
| **Testschritte** | 1. Hebe 120 CHF ab |
| **Erwartetes Resultat** | Saldo ist 180 CHF. |

### T-04
| | |
|---|---|
| **Testfall ID** | T-04 |
| **Titel** | Privatkonto kann bis zur Limite überzogen werden |
| **Beschreibung** | Bezüge bis zur Überzugslimite sind erlaubt (R2). |
| **Vorbedingung** | • Privatkonto mit Saldo 100 CHF<br>• Überzugslimite 1 000 CHF |
| **Testschritte** | 1. Hebe 99.99 / 100 / 100.01 / 600 / 1 099.99 / 1 100 CHF ab |
| **Erwartetes Resultat** | Bezug erfolgreich, Saldo 0.01 / 0 / −0.01 / −500 / −999.99 / −1 000 CHF. |

### T-05
| | |
|---|---|
| **Testfall ID** | T-05 |
| **Titel** | Privatkonto über die Limite wird abgelehnt |
| **Beschreibung** | Bezüge, welche die Überzugslimite überschreiten, werden abgelehnt (R2). |
| **Vorbedingung** | • Privatkonto mit Saldo 100 CHF<br>• Überzugslimite 1 000 CHF |
| **Testschritte** | 1. Hebe 1 100.01 / 5 000 CHF ab |
| **Erwartetes Resultat** | `InvalidOperationException`, Saldo bleibt 100 CHF. |

### T-06
| | |
|---|---|
| **Testfall ID** | T-06 |
| **Titel** | Sparkonto kann nicht überzogen werden |
| **Beschreibung** | Ein Sparkonto erlaubt Bezüge nur bis zum Saldo (R3). |
| **Vorbedingung** | • Sparkonto mit Saldo 200 CHF |
| **Testschritte** | 1. Hebe 199.99 / 200 CHF ab (gültig)<br>2. Hebe 200.01 CHF ab (ungültig) |
| **Erwartetes Resultat** | 1. Saldo 0.01 / 0 CHF<br>2. `InvalidOperationException`, Saldo bleibt 200 CHF. |

### T-07
| | |
|---|---|
| **Testfall ID** | T-07 |
| **Titel** | Jugendkonto kann nicht überzogen werden |
| **Beschreibung** | Ein Jugendkonto erlaubt keinen negativen Saldo (R7). |
| **Vorbedingung** | • Jugendkonto mit Saldo 50 CHF, Bezugslimite 500 CHF |
| **Testschritte** | 1. Hebe 50.05 CHF ab |
| **Erwartetes Resultat** | `InvalidOperationException`, Saldo bleibt 50 CHF. |

### T-08
| | |
|---|---|
| **Testfall ID** | T-08 |
| **Titel** | Bezugslimite pro Bezug beim Jugendkonto |
| **Beschreibung** | Ein einzelner Bezug darf die Limite nicht überschreiten, mehrere Bezüge sind aber erlaubt (R13). |
| **Vorbedingung** | • Jugendkonto mit Saldo 2 000 CHF<br>• Bezugslimite 500 CHF |
| **Testschritte** | 1. Hebe 499.99 / 500 CHF ab<br>2. Hebe 500.01 CHF ab<br>3. Hebe zweimal 500 CHF ab |
| **Erwartetes Resultat** | 1. Bezug erfolgreich<br>2. `InvalidOperationException`, Saldo bleibt 2 000 CHF<br>3. Saldo 1 000 CHF |

### T-09
| | |
|---|---|
| **Testfall ID** | T-09 |
| **Titel** | Jahresgebühr beim Privatkonto |
| **Beschreibung** | Beim Jahresabschluss wird eine fixe Gebühr belastet, auch über die Überzugslimite hinaus (R11). |
| **Vorbedingung** | • Privatkonto mit Saldo 0 CHF, Überzugslimite 0 CHF |
| **Testschritte** | 1. Führe den Jahresabschluss durch |
| **Erwartetes Resultat** | Saldo −60 CHF. |

### T-10
| | |
|---|---|
| **Testfall ID** | T-10 |
| **Titel** | Spar- und Jugendkonto sind gebührenfrei |
| **Beschreibung** | Beim Jahresabschluss werden keine Gebühren belastet (R10). |
| **Vorbedingung** | • Sparkonto bzw. Jugendkonto mit Saldo 100 CHF, keine aufgelaufenen Zinsen |
| **Testschritte** | 1. Führe den Jahresabschluss durch |
| **Erwartetes Resultat** | Saldo bleibt 100 CHF. |

### T-11
| | |
|---|---|
| **Testfall ID** | T-11 |
| **Titel** | Zahlungsaufträge ab dem 11. kostenpflichtig |
| **Beschreibung** | 10 Zahlungsaufträge pro Jahr sind gratis, jeder weitere kostet 1.50 CHF (R12). |
| **Vorbedingung** | • Privatkonto mit Saldo 1 000 CHF<br>• Sparkonto als Zielkonto<br>• Im laufenden Jahr noch keine Zahlungsaufträge |
| **Testschritte** | 1. Erfasse 1 / 9 / 10 / 11 / 15 Zahlungsaufträge à 10 CHF mit Termin heute<br>2. Führe die Tagesverarbeitung durch |
| **Erwartetes Resultat** | Gebühr für 0 / 0 / 0 / 1 / 5 Aufträge, z.B. bei 11 Aufträgen Saldo 1 000 − 110 − 1.50 = 888.50 CHF. |

### T-12
| | |
|---|---|
| **Testfall ID** | T-12 |
| **Titel** | Zinsvergleich der Kontotypen |
| **Beschreibung** | Privatkonto hat tieferen Zins als Sparkonto (R1), Jugendkonto hat Vorzugszins (R8). |
| **Vorbedingung** | • Je ein Privat-, Spar- und Jugendkonto |
| **Testschritte** | 1. Vergleiche die Habenzinssätze |
| **Erwartetes Resultat** | Privat (0.5 %) < Spar (1.5 %) < Jugend (2.5 %). |

### T-13
| | |
|---|---|
| **Testfall ID** | T-13 |
| **Titel** | Zins ist nicht kundenabhängig |
| **Beschreibung** | Zwei Jugendkonten verschiedener Kunden haben denselben Zins (R5). |
| **Vorbedingung** | • Zwei Kunden mit verschiedenem Alter |
| **Testschritte** | 1. Eröffne für beide ein Jugendkonto<br>2. Vergleiche die Zinssätze |
| **Erwartetes Resultat** | Zinssätze sind gleich. |

### T-14
| | |
|---|---|
| **Testfall ID** | T-14 |
| **Titel** | Zinsen werden täglich berechnet und separat aufsummiert |
| **Beschreibung** | Soll- und Habenzins werden pro Tag berechnet, getrennt summiert und noch nicht gutgeschrieben (R15). |
| **Vorbedingung** | • Privatkonto mit Saldo 3 650 CHF, Überzugslimite 5 000 CHF |
| **Testschritte** | 1. Berechne die Tageszinsen<br>2. Hebe 7 300 CHF ab (Saldo −3 650 CHF)<br>3. Berechne die Tageszinsen |
| **Erwartetes Resultat** | Habenzins 3 650 × 0.5 % / 365 = 0.05 CHF, Sollzins 3 650 × 8 % / 365 = 0.80 CHF, beide separat. Saldo unverändert. |

### T-15
| | |
|---|---|
| **Testfall ID** | T-15 |
| **Titel** | Zinsen werden beim Jahresabschluss gutgeschrieben |
| **Beschreibung** | Die aufgelaufenen Zinsen werden erst beim Jahresabschluss gerundet gutgeschrieben (R15). |
| **Vorbedingung** | • Jugendkonto mit Saldo 1 000 CHF |
| **Testschritte** | 1. Berechne 365 Mal die Tageszinsen<br>2. Führe den Jahresabschluss durch |
| **Erwartetes Resultat** | Saldo 1 025.00 CHF, aufgelaufene Zinsen 0 CHF. |

### T-16
| | |
|---|---|
| **Testfall ID** | T-16 |
| **Titel** | Jugendkonto nur für Jugendliche unter 20 |
| **Beschreibung** | Die Eröffnung ist nur möglich, wenn der Kunde am Eröffnungstag jünger als 20 ist (R6). |
| **Vorbedingung** | • Bankdatum 15.06.2026 |
| **Testschritte** | 1. Eröffne ein Jugendkonto für Geburtsdatum 01.01.2010 / 16.06.2006<br>2. Eröffne ein Jugendkonto für Geburtsdatum 15.06.2006 / 14.06.2006 / 01.03.1990 |
| **Erwartetes Resultat** | 1. Konto wird eröffnet<br>2. `ArgumentException`, kein Konto eröffnet |

### T-17
| | |
|---|---|
| **Testfall ID** | T-17 |
| **Titel** | Bezug über der Limite erst 3 Monate nach Bezugsantrag |
| **Beschreibung** | Beim Sparkonto sind Bezüge über der Limite nur mit einem Antrag möglich, der mindestens 3 Monate alt ist (R4\*). |
| **Vorbedingung** | • Sparkonto mit Saldo 20 000 CHF, Limite ohne Antrag 5 000 CHF<br>• Bankdatum 15.01.2026 |
| **Testschritte** | 1. Stelle einen Bezugsantrag über 8 000 CHF<br>2. Setze das Datum auf 14.04.2026 und hebe 8 000 CHF ab<br>3. Setze das Datum auf 15.04.2026 und hebe 8 000 CHF ab |
| **Erwartetes Resultat** | 2. `InvalidOperationException`<br>3. Bezug erfolgreich, Saldo 12 000 CHF, Antrag verbraucht |

### T-18
| | |
|---|---|
| **Testfall ID** | T-18 |
| **Titel** | Aufträge nur ab Privatkonto |
| **Beschreibung** | Zahlungs- und Daueraufträge sind nur für Privatkonten möglich (R9\*). |
| **Vorbedingung** | • Sparkonto und Jugendkonto vorhanden |
| **Testschritte** | 1. Erfasse einen Zahlungsauftrag ab Sparkonto<br>2. Erfasse einen Dauerauftrag ab Jugendkonto |
| **Erwartetes Resultat** | Jeweils `InvalidOperationException`. |

### T-19
| | |
|---|---|
| **Testfall ID** | T-19 |
| **Titel** | Zahlungsauftrag wird am Termin ausgeführt |
| **Beschreibung** | Der Betrag wird genau am gewünschten Termin auf das Zielkonto überwiesen (S1 / AK1, R14\*). |
| **Vorbedingung** | • Privatkonto mit Saldo 5 000 CHF, Sparkonto als Zielkonto<br>• Bankdatum 01.02.2026 |
| **Testschritte** | 1. Erfasse einen Zahlungsauftrag über 100 CHF auf den 10.02.2026<br>2. Verarbeite die Tage bis 09.02.<br>3. Verarbeite den 10.02. |
| **Erwartetes Resultat** | 2. Auftrag offen, Zielkonto 0 CHF<br>3. Auftrag ausgeführt, Quelle 4 900 CHF, Ziel 100 CHF |

### T-20
| | |
|---|---|
| **Testfall ID** | T-20 |
| **Titel** | Dauerauftrag wird jeden Monat termingerecht ausgeführt |
| **Beschreibung** | Ein aktiver Dauerauftrag wird an jedem Termin ausgeführt (S3 / AK31, AK32). |
| **Vorbedingung** | • Privatkonto mit Saldo 5 000 CHF, Sparkonto als Zielkonto<br>• Dauerauftrag 1 000 CHF monatlich ab 05.02.2026 |
| **Testschritte** | 1. Verarbeite die Tage bis zum Stichtag 04.02. / 05.02. / 04.03. / 05.03. / 05.04. |
| **Erwartetes Resultat** | Zielkonto 0 / 1 000 / 1 000 / 2 000 / 3 000 CHF. |

### T-21
| | |
|---|---|
| **Testfall ID** | T-21 |
| **Titel** | Dauerauftrag deaktivieren und reaktivieren |
| **Beschreibung** | Ein deaktivierter Dauerauftrag wird nicht ausgeführt, nach der Reaktivierung wieder, verpasste Termine werden nicht nachgeholt (S5 / AK51, AK52). |
| **Vorbedingung** | • Dauerauftrag 1 000 CHF monatlich ab 05.02.2026, im Februar ausgeführt |
| **Testschritte** | 1. Deaktiviere den Auftrag<br>2. Verarbeite die Tage bis 10.03.<br>3. Reaktiviere den Auftrag<br>4. Verarbeite die Tage bis 05.04. |
| **Erwartetes Resultat** | Zielkonto 2 000 CHF (Februar und April, März ausgelassen). |

### T-22
| | |
|---|---|
| **Testfall ID** | T-22 |
| **Titel** | Dauerauftrag löschen |
| **Beschreibung** | Ein gelöschter Dauerauftrag ist nicht mehr in der Auftragsliste und wird nicht ausgeführt (S6 / AK6). |
| **Vorbedingung** | • Dauerauftrag 1 000 CHF monatlich ab 05.02.2026 |
| **Testschritte** | 1. Lösche den Dauerauftrag<br>2. Verarbeite die Tage bis 10.03.<br>3. Lösche ihn ein zweites Mal |
| **Erwartetes Resultat** | 2. Nicht mehr in der Auftragsliste, Zielkonto 0 CHF<br>3. `InvalidOperationException` |
