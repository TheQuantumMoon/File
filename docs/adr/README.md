# Architecture Decision Records (ADR)

![ADR](https://img.shields.io/badge/Docs-ADR%20Log-0052CC?style=flat-square) ![MADR](https://img.shields.io/badge/Format-MADR-2ea44f?style=flat-square)

*Overzicht van alle architecturale en scope-beslissingen binnen het projectteam (Rintjo, Arnout, Rowald, Adel)*

---

## Overzicht van Beslissingen

| ADR | Titel | Status | Datum | Gerelateerd Issue |
| :--- | :--- | :--- | :--- | :--- |
| [0000](ADR's/0000-template.md) | Template voor nieuwe ADR's | Template | — | — |
| [0001](ADR's/0001-tech-stack-en-architectuurstijl.md) | Tech stack (React, .NET 10, PostgreSQL) & Desktop-first SPA | Accepted | 2026-11-17 | `#3` |
| [0002](ADR's/0002-hybride-opslag-3nf-eav-en-metadata.md) | Hybride data-opslag: 3NF/EAV-model vs. Metadata & SharePoint-links | Accepted | 2026-11-17 | `#3` |
| [0003](ADR's/0003-focus-op-opslag-en-combined-csv-export.md) | Geen in-app grafieken of indexberekeningen; focus op Combined CSV-export | Accepted | 2026-11-17 | `#3` |
| [0004](ADR's/0004-versiebeheer-audit-trail-en-onafhankelijke-locaties.md) | Versiebeheer, Audit Trail (`WIJZIGING_LOG`) en onafhankelijke `LOCATIE`-entiteit | Accepted | 2026-11-22 | `#4` |
| [0005](ADR's/0005-authenticatie-en-losgekoppelde-ckan-integratie.md) | JWT/Identity autorisatie & losgekoppelde CKAN REST API-publicatie | Accepted | 2026-11-22 | `#4` |

---

## Werkwijze voor het Team

1. **Maak een `[DOC]`-issue aan** op GitHub (bv. `[DOC] ADR-0006 Keuze voor Excel-parser library`).
2. **Start een branch** vanaf `main` volgens onze naamgevingsconventie: `docs/<issue-nr>-adr-0006-korte-titel`.
3. **Kopieer `ADR's/0000-template.md`** naar `ADR's/000X-korte-titel.md` en vul alle secties in (*Context, Considered Options, Decision Outcome, Consequences*).
4. **Voeg de nieuwe ADR toe** aan de overzichtstabel bovenaan dit bestand (`docs/adr/README.md`).
5. **Open een Pull Request** (`[DOC] ADR-0006 ... (#nr)`) zodat het volledige team de beslissing kan reviewen en goedkeuren (*Status: Accepted*).