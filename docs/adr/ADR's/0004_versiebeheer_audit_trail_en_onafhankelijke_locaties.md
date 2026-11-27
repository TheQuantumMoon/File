# ADR-0004: Versiebeheer, Audit Trail (`WIJZIGING_LOG`) en onafhankelijke `LOCATIE`-entiteit

* **Status:** Accepted
* **Datum:** 2026-11-22
* **Beslissers:** Rintjo, Arnout, Rowald, Adel
* **Gerelateerd Issue:** #4

---

## Context and Problem Statement

Onderzoekers van HWT werken samen aan gedeelde projecten en moeten foutieve meetwaarden (bijv. een kommafout die pas tijdens een R-analyse opvalt) achteraf in de databank kunnen corrigeren, mits elke wijziging traceerbaar blijft (vragen 2.5, 2.8, 5.2). Daarnaast moet er onderscheid zijn tussen een `WERKVERSIE` en een `FINAAL` gekeurde dataset (mail Cornelis), en moeten onderzoekers bij upload kunnen controleren of de ingeladen data klopt (vraag 4.5). Tijdens de technische review van het v2-ERD werd bovendien opgemerkt dat `LOCATIE` via `project_id` dubbel gekoppeld was (ook via `STAALNAME -> DATASET_VERSIE -> PROJECT`) en dat fysieke meetpunten over projecten heen hergebruikt worden. Hoe borgen we datakwaliteit, traceerbaarheid en een zuivere 3NF-structuur?

---

## Decision Drivers

* **Volledige traceerbaarheid (Audit Trail):** Elke handmatige cel-correctie achteraf moet onweerlegbaar vastleggen *wie* wat heeft gewijzigd, *wanneer*, en met welke *reden*.
* **Datakwaliteit bij import:** Voorkomen dat foutief geparste Excel-bestanden direct de database vervuilen zonder controle door de gebruiker.
* **3NF-normalisatie & Herbruikbaarheid:** Meetpunten (zoals `COL8` of `OOST1`) worden in meerdere monitoringsprojecten bemonsterd en mogen niet gedupliceerd worden in `LOCATIE`.

---

## Considered Options

1. **Import-preview vóór opslag + `DATASET_VERSIE` (`WERKVERSIE`/`FINAAL`) + cel-niveau `WIJZIGING_LOG` + onafhankelijke `LOCATIE`-tabel zonder `project_id`**
2. **Overschrijven van metingen zonder historiek en `LOCATIE` genest onder `PROJECT`**

---

## Decision Outcome

**Gekozen optie:** **Optie 1 — Import-preview, versiebeheer op bestandsniveau, cel-niveau `WIJZIGING_LOG` en een onafhankelijke `LOCATIE`-entiteit**, omdat hiermee zowel versie-heruploads als individuele cel-correcties zuiver gescheiden blijven en het datamodel vrij is van circulaire/dubbele foreign keys.

### Consequences

* **Positief:**
  * **Import-preview:** Na het uploaden van een Excel-bestand toont de UI eerst de geparste rijen; pas na bevestiging door de gebruiker wordt het record in `DATASET_VERSIE` opgeslagen.
  * **Scheiding her-upload vs. cel-correctie:** Een volledige her-upload maakt een nieuw `DATASET_VERSIE`-record aan (`versie_nummer + 1`), terwijl een handmatige aanpassing van één cel in de Data Explorer één record wegschrijft in `WIJZIGING_LOG` (met `oude_waarde`, `nieuwe_waarde`, `reden`, gebruiker en timestamp).
  * **Zuivere 3NF-structuur:** Door `project_id` uit `LOCATIE` te verwijderen, fungeert `LOCATIE` als centrale catalogus van vaste meetpunten en loopt de projectkoppeling eenduidig via `STAALNAME -> DATASET_VERSIE -> PROJECT`.
* **Negatief / Trade-offs:**
  * Bij het opzetten van de EF Core migraties moet scherp gewaakt worden dat enkel effectief gebruikte kolommen in `PROJECT` en `DATASET_VERSIE` worden gemigreerd om database-bloat te vermijden.