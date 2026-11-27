# Stand-up Meeting – Dag 2

**Datum:** 24 november 2026  
**Locatie:** Lokaal MERC4.020  
**Aanwezigen:** Rowald, Adel, Rintjo, Arnout

---

## Algemene afspraken

- **Deployment (Nutanix):** Zodra we toegang hebben tot Nutanix, onderzoeken we of we via GitHub Actions een CI/CD-pipeline kunnen opzetten die de applicatie automatisch online publiceert bij een merge naar `main`.
- **Configuratie & Secrets:** Eventuele connection strings bewaren we voorlopig lokaal in een `.env`-bestand.
- **Pauze:** Om 12:00 uur houden we gezamenlijk middagpauze.

---

## Reflectie op Dag 1

De eerste dag verliep vlot: we hebben het werk goed kunnen verdelen en al mooie, concrete stappen gezet. De precieze scope van de opdracht is hier en daar nog wat onduidelijk, maar de geplande meeting met de klant (Product Owner) zal hier hopelijk snel meer helderheid over scheppen.

---

## Voortgang per teamlid (Gisteren)

- **Rowald**
  - **Status:** Focus van gisteren grotendeels gerealiseerd.
  - **Databanken & Documentatie:** De `README` in `/docs` bijgewerkt met instructies voor het opzetten van de databanken (**PostgreSQL** en **CKAN**).
  - **Backend & Infrastructuur:** Entity Framework (EF) opgezet en gekoppeld aan de PostgreSQL-tabellen, en *branch protections* op `main` ingesteld in GitHub. Een eerste aanzet gemaakt voor de Identity Server (hier moeten nog enkele instellingen voor worden aangepast).
  - **Blokkade:** De werking en integratie van CKAN zijn nog deels onduidelijk.

- **Adel**
  - **Status:** Goed van start gegaan, maar als team besloten om een andere aanpak/richting te volgen voor dit onderdeel.
  - **Authenticatie & Rollen:** Gewerkt aan de authenticatie en gebruikersrollen (*Beheerder*, *Onderzoeker* en *Student*). Dit liep eerst vast, maar is met ondersteuning van de groep goed opgelost.
  - **Kwaliteit & Refactoring:** Unit tests geschreven (met behulp van AI en handmatig gecontroleerd) en de databasebestanden gerefactord.

- **Rintjo**
  - **Status:** Focus van gisteren al voor de helft afgerond.
  - **Frontend:** Domeintypes voorzien voor de verschillende gebruikersrollen, de API-client voorbereid inclusief afhandeling van HTTP-foutcodes, en de frontend beveiligd tegen script-injecties (XSS). Alle Vite-tests slagen.
  - **DevOps & Git-workflow:** GitHub Actions en branch rulesets verbeterd zodat merges naar `main` strikt gecontroleerd worden, en de naming conventions voor branches en Pull Requests gerefactord.

- **Arnout**
  - **Status:** Focus grotendeels behaald.
  - **Backend:** De API-laag uitgebreid zodat Excel-bestanden via HTTPS geüpload kunnen worden en worden omgezet naar C#-datamodellen (`DataTable`).
  - **DevOps:** Meegewerkt aan het opzetten en verfijnen van de GitHub Actions en branch rulesets.

---

## Focus van de dag

- **Algemeen (Team):**
  - Vragenlijst opstellen voor de meeting met de klant.
  - Werken aan een eerste mockup voor de klant.
- **Rowald:**
  - Samen met Adel de CRUD-flow ontwikkelen.
  - Verder focussen op de authenticatie van gebruikers in de backend.
- **Adel:**
  - Samen met Rowald de CRUD-flow ontwikkelen.
- **Rintjo:**
  - De PO-meeting met de klant voorbereiden (vragen en eventuele mockup).
  - Verder werken aan `[US] Authenticatie en rolgebaseerde toegang` (Frontend): loginpagina, *protected routes* en een actieve rolbadge in de UI.
- **Arnout:**
  - Verder werken aan de backend-import zodat naast `.xlsx` ook `.csv`-bestanden geaccepteerd worden.
  - De geïmporteerde bestanden parsen en omzetten naar relevante, getypeerde C#-objecten.