# Stand-up Meeting – Dag 1

**Datum:** 23 november 2026  
**Locatie:** Lokaal MERC4.017  
**Aanwezigen:** Rowald, Adel, Rintjo, Arnout

---

## Algemene afspraken

- **Documentatie:** We volgen zo veel mogelijk de richtlijnen en werkwijzers zoals beschreven in de `/docs`-map van de repository.
- **Git-workflow:**
  - We werken met een `main`- en een `dev`-branch.
  - Voor elke nieuwe functie of aanpassing maak je vanuit `dev` een nieuwe branch aan volgens het format: `feature/naam-feature` (en merge je deze via een Pull Request terug naar `dev`).
- **Sociaal:** Vanmiddag gaan we met z'n drieën een broodje halen en lunchen in het lokaal.

---

## Voortgang per teamlid

- **Rowald**
  - Begonnen met het updaten van de `README` voor de databanken, zodat iedereen weet hoe deze lokaal opgestart moeten worden:
    - **PostgreSQL:** Wordt gebruikt voor de Identity Server en de relationele databank.
    - **CKAN:** Wordt gebruikt als onderzoeksdatabank voor de historische Excel-bestanden.
  - **Status & Hosting:** We starten lokaal en schakelen later over op de online omgevingen. Waar PostgreSQL gehost gaat worden is nog onbekend; deze vraag staat open bij de lector.
  - **Blokkade / Actiepunt:** Er zijn opstartproblemen met CKAN. Rintjo heeft hierover al een vraag gesteld aan Ken; Rowald zorgt dat CKAN lokaal werkend wordt en legt dit daarna uit aan het team.

- **Adel**
  - Heeft zich ingelezen in het schrijven en opzetten van **Unit Tests**.

- **Rintjo**
  - **Documentatie & Architectuur:** Heeft _Architecture Decision Records_ (ADR-files) naar de repo gepusht met uitgebreide verantwoording over onze technologiekeuzes en werkprocessen, en heeft de werkwijzers toegelicht aan het team.
  - **Projectmanagement (Kanban):** Heeft User Stories aangemaakt op het bord met de tag `[US]`. _Afspraak:_ Wil je een onderdeel hiervan uitwerken, maak dan een **sub-issue** aan onder de betreffende User Story.
  - **DevOps & Frontend:** Heeft de basis voor DevOps opgezet en de React-frontend geïnitialiseerd (Vite + Yarn, TypeScript, ESLint, mappenstructuur en een aangepaste `index`).

- **Arnout**
  - Heeft de backend opgezet met het **ASP.NET Web API**-template, inclusief een projectspecifieke mappenstructuur en een **xUnit**-testproject.
  - Heeft de opzet en structuur van de backend toegelicht aan de rest van het team.

---

## Focus van de dag

- **Rowald:**
  - CKAN en PostgreSQL lokaal klaarzetten en documenteren voor de hele groep.
  - GitHub Secrets en _branch protection_ op `main` configureren.
- **Adel:**
  - Werken aan `[US] Authenticatie en rolgebaseerde toegang` – **Backend** (`#9`).
- **Rintjo:**
  - Werken aan `[US] Authenticatie en rolgebaseerde toegang` – **Frontend** (`#9`).
- **Arnout:**
  - Werken aan `[US] Excel- of CSV-meetresultaten (P_1/P_2) importeren als WERKVERSIE` – **Backend** (`#12`).
  - Het bijhouden en vastleggen van de dagelijkse stand-up meetings op zich nemen.
