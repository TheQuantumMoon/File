# ADR-0003: Geen in-app grafieken of indexberekeningen; focus op Combined CSV-export

* **Status:** Accepted
* **Datum:** 2026-11-17
* **Beslissers:** Rintjo, Arnout, Rowald, Adel
* **Gerelateerd Issue:** #3

---

## Context and Problem Statement

In onze oorspronkelijke ontwerpaannames hadden we ingezet op interactieve dashboards/grafieken in React, automatische meetbereik- en outlier-validaties, en een C#-rekenmodule voor de biologische MMIF-index (`TAX`, `EPT`, `NST`, `SWD`, `MTS`). Uit de klantfeedback (vragen 1.1, 2.8, 2.9, 3.1–3.4, 4.1, 8.1 en 8.3) bleek echter dat elke onderzoeker zijn eigen analyses uitvoert in R, Python (Jupyter) of QGis, en dat het grootste tijdsverlies vandaag zit in het manueel samenvoegen van Excel-tabbladen tot een uniforme CSV. Waar leggen we de functionele grens van onze applicatie?

---

## Decision Drivers

* **Maximale tijdsbesparing voor eindgebruikers:** Het elimineren van handmatig kopieer- en plakwerk tussen fysico-chemische en biologische Excel-bestanden is pijn- en prioriteitspunt #1 van HWT.
* **Betrouwbaarheid van broncijfers:** Berekeningen (zoals gemiddelden van replica's en MMIF-scores) gebeuren al in de labo-Excel; herberekenen in C# introduceert risico op afwijkingen per projecttype.
* **Haalbare scope voor projectweek:** Door geen zware charting-libraries of formule-engines te bouwen, blijft maximale ontwikkeltijd over voor import, filtering, audit-logging en export.

---

## Considered Options

1. **Focus op betrouwbare import van finale waarden + Data Explorer met 6 filters en Combined CSV-export (geen grafieken of herberekeningen in C#)**
2. **Volledig analyseplatform met React-grafieken, outlier-detectie en ingebouwde MMIF-berekening**

---

## Decision Outcome

**Gekozen optie:** **Optie 1 — Focus op betrouwbare import van finale waarden en een krachtige Combined CSV-export**, omdat dit exact aansluit bij de dagelijkse onderzoekswerkwijze in R, Python en QGis en alle overbodige domeinlogica uit de backend verwijdert.

### Consequences

* **Positief:**
  * `TemplateImportService` leest uitsluitend de finale gemiddelden uit het tabblad `Measurements` (fysico-chemie) en de ruwe organismen-tellingen + finale `finale_mmif_score` uit het tabblad `Data` (biologie), met behoud van originele locatiecodes (`COL8`, `COL9`).
  * `CombinedCsvExportService` voegt fysico-chemie en biologie naadloos samen tot één uniform CSV-bestand op basis van de 6 verplichte filters (*project, locatie, tijdstip, jaar, parameter, versie*).
  * De database-tabellen en backend-services blijven compact, overzichtelijk en makkelijker te testen.
* **Negatief / Trade-offs:**
  * Gebruikers zien binnen de webapplicatie geen visuele trendgrafieken of kaarten; hiervoor downloaden zij de CSV voor R, Python of QGis.
  * Eventuele typfouten in de ingeladen Excel worden niet automatisch tegengehouden door een meetbereik-grens, maar worden achteraf gecorrigeerd via de audit-trail (zie ADR-0004).