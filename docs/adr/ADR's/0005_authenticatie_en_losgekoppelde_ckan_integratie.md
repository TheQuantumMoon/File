# ADR-0005: JWT/Identity autorisatie & losgekoppelde CKAN REST API-publicatie

* **Status:** Accepted
* **Datum:** 2026-11-22
* **Beslissers:** Rintjo, Arnout, Rowald, Adel
* **Gerelateerd Issue:** #4

---

## Context and Problem Statement

Voor de toegangscontrole vroeg Dorien (vragen 5.1–5.4) om drie rollen (**Beheerder** met verwijder- en gastcode-rechten, **Onderzoeker** met lees-/upload-/wijzigrechten zonder verwijderrechten, en **Student/Gast** met enkel lees-/exportrechten), bij voorkeur met een HoGent-account. In v1 was hiervoor een aparte Duende Identity Server ingetekend, maar tijdens de projectweek hebben we geen productie-toegang tot Microsoft Entra ID van HoGent. Daarnaast stelde dr. Cornelis Stal voor om afgeronde datasets te publiceren naar HoGent CKAN (`cads.hogent.be/metadata`), waarbij we tijdens de review opmerkten dat de CKAN-push niet automatisch bij elke lokale CSV-download mag afgaan. Hoe richten we authenticatie en CKAN-publicatie pragmatisch in voor de projectweek?

---

## Decision Drivers

* **Onafhankelijkheid tijdens de projectweek:** Geen blokkerende afhankelijkheden op externe IT-diensten van HoGent voor SSO-configuratie of productie-API-keys.
* **Veiligheid & Rolscheiding:** Strikte afdwinging op API-niveau dat alleen een `Beheerder` datasets mag verwijderen en gastcodes kan genereren.
* **Controle over Open Science publicaties:** Onderzoekers moeten vaak tussentijds een CSV downloaden voor R/Python zonder dat een werkversie meteen publiek naar CKAN wordt gepusht.

---

## Considered Options

1. **Standaard ASP.NET Core Identity / JWT met role-based authorization (`Beheerder`, `Onderzoeker`, `Student_Gast`) + expliciete, losgekoppelde CKAN-publicatieknop (getest tegen lokale CKAN Docker-container)**
2. **Volledige Duende Identity Server + directe HoGent Entra ID SSO en automatische CKAN-push bij elke CSV-export**

---

## Decision Outcome

**Gekozen optie:** **Optie 1 — Standaard JWT / ASP.NET Core Identity en een losgekoppelde CKAN REST API-publicatie**, omdat het team hiermee vanaf dag 1 volledig zelfstandig en lokaal (via Docker) end-to-end kan ontwikkelen en demoën, terwijl de architectuur klaar blijft voor latere koppeling met HoGent SSO en productie-CKAN.

### Consequences

* **Positief:**
  * Duende Identity Server is geschrapt, wat aanzienlijk veel configuratie- en licentiecomplexiteit bespaart.
  * Via Role-Based Access Control (RBAC) in .NET 10 en route-guards in React zijn de rechten van `Beheerder`, `Onderzoeker` en `Student_Gast` (inclusief tijdelijke gastcodes) direct aantoonbaar.
  * CSV-export (`GET /api/v1/export/combined-csv`) en CKAN-publicatie (`POST /api/v1/projects/{id}/publish-ckan` via `package_create` en `resource_create`) zijn twee gescheiden acties; enkel datasets met status `FINAAL` kunnen naar CKAN gepusht worden.
  * Via een lokale CKAN-container in `docker-compose.yml` kan de volledige Open Science flow veilig gedemonstreerd worden tijdens de tussentijdse en eindpresentatie.
* **Negatief / Trade-offs:**
  * Gebruikers loggen tijdens de demo in met ge-seede `@hogent.be` testaccounts of een gegenereerde gastcode in plaats van echte Microsoft Entra ID single sign-on.