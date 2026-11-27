# ADR-0002: Hybride data-opslag: 3NF/EAV-model vs. Metadata & SharePoint-links

* **Status:** Accepted
* **Datum:** 2026-11-17
* **Beslissers:** Rintjo, Arnout, Rowald, Adel
* **Gerelateerd Issue:** #3

---

## Context and Problem Statement

Onderzoekscentrum HWT beheert zeer uiteenlopende datasets: gestandaardiseerde maandelijkse oppervlaktewatermonitoring (`P_1`, `P_2`), standaard waterkwaliteitsanalyses (`DV_1`), maar ook sterk wisselende waterzuiveringsprojecten (`DV_2`) en hoogfrequente online sensordata. Daarnaast gaf Dorien aan (vraag 2.6) dat zij zelfstandig nieuwe parameters en eenheden moet kunnen toevoegen zonder tussenkomst van een programmeur, en dat voor afwijkende bestanden (`DV_2` en sensoren) een link naar SharePoint/Teams volstaat (vraag 1.3, 2.2, 2.7, 6.6). Hoe modelleren we de database zodat deze zowel flexibel ('kneedbaar') als haalbaar blijft?

---

## Decision Drivers

* **Kneedbaarheid zonder schema-migraties:** Beheerder Dorien moet via de UI nieuwe chemische stoffen of biologische taxa met basiseenheid kunnen toevoegen.
* **Prioritering klant (Reeks `P` & `DV_1`):** Volledige rij-per-rij meetopslag is enkel gewenst voor de standaardtemplates (`P_1`, `P_2`, `DV_1`), terwijl voor `DV_2` en online sensoren enkel projectmetadata en de bronlink nodig zijn.
* **Intern gebruik:** De tool is uitsluitend voor intern HWT-gebruik (vraag 6.3), waardoor multi-tenant organisatiescheiding overbodig is.

---

## Considered Options

1. **Hybride 3NF + Entity-Attribute-Value (EAV) model in PostgreSQL met ondersteuning voor Metadata-only projecten (`sharepoint_url`)**
2. **Strikte kolommen per parameter in brede SQL-tabellen**
3. **Volledige tijdreeks- en meetdata-opslag voor alle projecttypen (inclusief alle `DV_2`-bestanden en online sensoren)**

---

## Decision Outcome

**Gekozen optie:** **Optie 1 — Hybride 3NF + EAV-model met ondersteuning voor Metadata-only projecten**, omdat de koppeltabel `METING` tussen `STAALNAME` en `PARAMETER` het mogelijk maakt om oneindig veel nieuwe stoffen en taxa toe te voegen zonder DDL-wijzigingen, terwijl het veld `sharepoint_url` op `PROJECT` (en een metadata-tabblad bij import) afwijkende projecten doorzoekbaar maakt zonder onnodige parser-complexiteit.

### Consequences

* **Positief:**
  * Dorien kan via het beheerscherm direct nieuwe `PARAMETER`-records (met `code`, `naam`, `standaard_eenheid` en `categorie`) aanmaken die meteen bruikbaar zijn bij Excel-imports.
  * Complexere of niet-gestandaardiseerde bestanden (`DV_2`, online sensoren) blokkeren de projectweek niet, maar zijn wel centraal vindbaar in de catalogus met een directe klikbare link naar SharePoint/Teams.
  * De tabel `ORGANISATIE` kon volledig geschrapt worden uit het 3NF-model.
* **Negatief / Trade-offs:**
  * Het genereren van een brede ("pivoted") tabel voor CSV-export vereist een groeperings- en transformatiestap in de .NET backend (`CombinedCsvExportService`).
  * Voor `DV_2` en online sensoren kunnen binnen het platform geen individuele meetwaarden gefilterd worden (enkel op projectmetadata).