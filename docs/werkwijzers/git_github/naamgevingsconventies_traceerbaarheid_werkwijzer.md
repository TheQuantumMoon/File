# Werkwijzer: Naamgevingsconventies & Traceerbaarheid

![Git](https://img.shields.io/badge/Git-F05032?style=flat-square&logo=git&logoColor=white) ![GitHub](https://img.shields.io/badge/GitHub-181717?style=flat-square&logo=github&logoColor=white) ![Conventional Commits](https://img.shields.io/badge/Conventional-Commits-2ea44f?style=flat-square)

*Standaarden voor uniforme benamingen van Issues, Branches, Commits en Pull Requests — Kerndoel: 100% Traceerbaarheid in GitHub*

---

## 1. Uniforme Naamgevingsconventie (End-to-End Mapping)

Gebruik voor elk type werk één vaste code die doorloopt in alle stappen van jullie workflow *(van GitHub Issue tot Pull Request)*. Hierdoor zie je in één oogopslag bij welk ticket een branch, commit of PR hoort.

| Type werk | Issue Titel | GitHub Label | Branch Naam | Commit Prefix | PR Titel |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **User Story / Feature** | `[US] Korte omschrijving` | `user-story` | `feat/<nr>-korte-slug` | `feat: ... (#<nr>)` | `[FEAT] Korte omschrijving (#<nr>)` |
| **Bugfix** | `[BUG] Korte omschrijving` | `bug` | `fix/<nr>-korte-slug` | `fix: ... (#<nr>)` | `[FIX] Korte omschrijving (#<nr>)` |
| **Documentatie** | `[DOC] Korte omschrijving` | `documentation` | `doc/<nr>-korte-slug` | `doc: ... (#<nr>)` | `[DOC] Korte omschrijving (#<nr>)` |
| **Refactoring / Tech Debt** | `[REF] Korte omschrijving` | `refactor` | `ref/<nr>-korte-slug` | `ref: ... (#<nr>)` | `[REF] Korte omschrijving (#<nr>)` |
| **CI/CD, Config & Setup** | `[CHORE] Korte omschrijving` | `chore` | `chore/<nr>-korte-slug` | `chore: ... (#<nr>)` | `[CHORE] Korte omschrijving (#<nr>)` |

> **Gouden Regel:** Gebruik altijd het **issuenummer (`<nr>`)** in zowel de branchnaam, de commit-boodschap als de PR-titel.

### Concreet Voorbeeld (Van Begin tot Eind)

| Stap | Onderdeel | Concreet Voorbeeld | Toelichting |
| :--- | :--- | :--- | :--- |
| **1** | **GitHub Issue (`#14`)** | `[US] Gebruiker kan inloggen met e-mailadres` | Aangemaakt via `user_story.md` met label `user-story`. |
| **2** | **Branch** | `feat/14-user-login` | Issuenummer vooraan in de slug zorgt voor directe koppeling in GitHub. |
| **3** | **Commit(s)** | `feat: add login endpoint and validation (#14)` | Atomaire commit volgens Conventional Commits + referentie `#14`. |
| **4** | **Pull Request** | `[FEAT] Gebruiker kan inloggen met e-mailadres (#14)` | Bevat `Closes #14` in de beschrijving zodat het issue automatisch sluit bij merge. |

---

## 2. Regels per Onderdeel

### Issue Titels & Labels

* **Vaste prefix:** Begin elke titel met `[US]`, `[BUG]`, `[DOC]`, `[REF]` of `[CHORE]`, gevolgd door een spatie en een hoofdletter.
* **Kort en concreet:** Beschrijf het gewenste resultaat of probleem in maximaal 6–8 woorden.
* **Bijpassend label:** Koppel elk issue aan één van de 5 kernlabels (`user-story`, `bug`, `documentation`, `refactor`, `chore`).

### Branch Namen

* **Formaat:** `<type>/<issuenummer>-<korte-slug>`
* **Kebab-case:** Gebruik uitsluitend kleine letters, cijfers en koppeltekens (`-`). Geen hoofdletters, spaties of underscores (`_`).
* **Voorbeelden:**
  * `feat/14-user-login`
  * `fix/23-null-pointer-checkout`
  * `docs/8-update-readme-setup`
  * `refactor/31-extract-auth-service`
  * `chore/5-configure-sigrid-ci`

### Commit Messages & Pull Requests

* **Commit prefix:** Gebruik `feat:`, `fix:`, `docs:`, `refactor:` of `chore:` in kleine letters, gevolgd door een Engelse omschrijving in gebiedende wijs en `(#<nr>)` op het einde.
* **PR-titel:** Neem de prefix over in blokhaken (`[FEAT]`, `[FIX]`, `[DOC]`, `[REF]`, `[CHORE]`) met het issuenummer tussen haakjes op het einde.
* **Automatisch sluiten:** Zet in de PR-beschrijving altijd `Closes #<nr>` of `Fixes #<nr>` zodat het ticket bij de merge automatisch naar **Done** verhuist op het Kanban-bord.

---

## 3. Frictieloos & Automatisch Afdwingen in de Repo

Afspraken in een document werken pas echt goed wanneer de repository-inrichting het team helpt om ze foutloos toe te passen.

### 1. Issue Templates in `.github/ISSUE_TEMPLATE/`

Zorg dat voor alle 5 werktypes een eigen template klaarstaat, zodat niemand nog een leeg (*Blank*) issue hoeft te openen:

| Bestand | Prefix | Label | Doel |
| :--- | :--- | :--- | :--- |
| `user_story.md` | `[US] ` | `user-story` | Nieuwe functionaliteit met INVEST & Gherkin criteria |
| `bug_report.md` | `[BUG] ` | `bug` | Fouten reproduceren en verwacht vs. werkelijk gedrag vastleggen |
| `documentation.md` | `[DOC] ` | `documentation` | Handleidingen, architectuurdiagrammen (Mermaid) en ADR's |
| `refactoring.md` | `[REF] ` | `refactor` | Codeverbeteringen en Sigrid CI tech-debt taken |
| `chore.md` | `[CHORE] ` | `chore` | CI/CD-pipelines, dependencies en repo-configuratie |

### 2. Branches Aanmaken vanuit het GitHub Issue

1. Open het toegewezen issue op GitHub *(bv. `#14`)*.
2. Klik in de rechterzijbalk onder **Development** op **Create a branch**.
3. GitHub genereert automatisch `<issuenummer>-titel-slug` *(bv. `14-us-gebruiker-kan-inloggen`)*.
4. Pas de prefix aan naar het juiste type *(bv. `feat/14-user-login`)* en kopieer de getoonde `git fetch` / `git checkout` commando's.

### 3. PR Template Standaardiseren (`.github/pull_request_template.md`)

Voeg bovenaan de checklist in `pull_request_template.md` een verplichte controle toe vóór de review start:

```markdown
- [ ] **Naamgeving:** PR-titel volgt `[FEAT] / [FIX] / [DOC] / [REF] / [CHORE] Korte omschrijving (#<nr>)`
- [ ] **Koppeling:** Beschrijving bevat `Closes #<nr>` of `Fixes #<nr>`
```

### 4. Automatische Validatie via GitHub Actions *(Optioneel)*

Voeg `.github/workflows/naming-check.yml` toe om bij elke Pull Request automatisch te controleren of zowel de **PR-titel** als de **branchnaam** aan de teamconventie voldoen:

```yaml
name: Naming Convention Check

on:
  pull_request:
    types: [opened, edited, synchronize, reopened]

jobs:
  validate-naming:
    runs-on: ubuntu-latest
    steps:
      - name: Check PR Title Format
        run: |
          TITLE="${{ github.event.pull_request.title }}"
          if [[ ! "$TITLE" =~ ^\[(FEAT|FIX|DOC|REF|CHORE)\]\ .+\ \(#[0-9]+\)$ ]]; then
            echo "❌ Ongeldige PR-titel: '$TITLE'"
            echo "✅ Verwacht formaat: [FEAT|FIX|DOC|REF|CHORE] Korte omschrijving (#123)"
            exit 1
          fi

      - name: Check Branch Name Format
        run: |
          BRANCH="${{ github.head_ref }}"
          if [[ ! "$BRANCH" =~ ^(feat|fix|docs|refactor|chore)/[0-9]+-[a-z0-9-]+$ ]]; then
            echo "❌ Ongeldige branchnaam: '$BRANCH'"
            echo "✅ Verwacht formaat: feat|fix|docs|refactor|chore/123-korte-slug"
            exit 1
          fi
```

---

## 4. Korte Checklist voor het Team

- [ ] **Issue:** Begint met `[US]`, `[BUG]`, `[DOC]`, `[REF]` of `[CHORE]` en heeft het juiste label.
- [ ] **Branch:** Begint met `feat/`, `fix/`, `docs/`, `refactor/` of `chore/` gevolgd door `<issuenummer>-slug`.
- [ ] **Commits:** Volgen Conventional Commits (`feat:`, `fix:`, `docs:`, `refactor:`, `chore:`) met `(#<nr>)`.
- [ ] **Pull Request:** Begint met `[FEAT]`, `[FIX]`, `[DOC]`, `[REF]` of `[CHORE]`, eindigt op `(#<nr>)` en bevat `Closes #<nr>`.