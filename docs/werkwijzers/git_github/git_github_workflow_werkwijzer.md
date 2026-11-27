# Werkwijzer: Git & GitHub Workflow

![Git](https://img.shields.io/badge/Git-F05032?style=flat-square&logo=git&logoColor=white) ![GitHub](https://img.shields.io/badge/GitHub-181717?style=flat-square&logo=github&logoColor=white) ![Agile Mini](https://img.shields.io/badge/Agile-Mini-2ea44f?style=flat-square)

*Standaarden, commando's en kwaliteitsregels voor versiebeheer binnen het projectteam — Kerndoel: Merge with Confidence & Clean Main Branch*

---

## 1. Waarom Git & Kernbegrippen

Git is een **Distributed Version Control System (VCS)** dat wijzigingen in bestanden bijhoudt. Elke developer beschikt lokaal over de volledige codehistoriek op zijn of haar eigen machine, wat versiebeheer en samenwerking veiliger en sneller maakt.

| Zonder Git | Met Git | Waarom cruciaal in Agile Mini? |
| :--- | :--- | :--- |
| Risico op overschrijven van elkaars werk | Automatische conflict-afhandeling | **Faster Feedback Loops:** Kleine, frequente commits zorgen voor kleinere Pull Requests, snellere code reviews en snellere integratie. |
| `"Final_final_v2.zip"` chaos | Duidelijke history log *(wie, wat, wanneer)* | **Full Traceability:** Door commits te linken aan GitHub Issues *(bv. `Fixes #123`)* koppel je het *wat* aan het *waarom*. |
| Geen eenvoudige rollback of audit trail | Veilig experimenteren & directe rollback | **Safe Changes:** Branches isoleren *work-in-progress* van `main`. Mislukt een experiment, dan verwijder je de branch zonder impact op het team. |

### De 5 Basisconcepten (Vocabulary)

| Concept | Categorie | Beschrijving | Voorbeeld / Indicator |
| :--- | :--- | :--- | :--- |
| **Repository (Repo)** | `STORAGE` | De database waarin je codehistoriek wordt opgeslagen. Bestaat lokaal in `.git` en remote op GitHub (`origin`). | `.git/` |
| **Commit** | `SNAPSHOT` | Een opgeslagen momentopname van wijzigingen met een unieke hash en een boodschap die het *wat* en *waarom* uitlegt. | `a1b2c3d` |
| **Push** | `SYNC` | Het versturen van lokale commits naar de remote server. Totdat je pusht, staat je werk enkel op je eigen machine. | `git push origin main` |
| **Branch** | `ISOLATION` | Een parallelle tijdlijn om veilig aan features te werken zonder de hoofdcodebase (`main`) te beïnvloeden. | `feature/login` |
| **Tag** | `BOOKMARK` | Een benoemde wijzer naar een specifieke commit, meestal om een release-versie te markeren. | `git tag v1.0.0` |

> **Pro Tip:** Zie **Branches** als je kladruimte (*draft workspace*) en **Commits** als *Save Game*-punten.

---

## 2. Branching Strategie & Workflow Keuze

Voor **Agile Mini** is het **Feature Branch** model de aanbevolen standaard (*Best Fit*).

| Workflow Model | Voordelen | Nadelen | Wanneer kiezen? |
| :--- | :--- | :--- | :--- |
| **Feature Branch** *(Best Fit)* | Code review via Pull Requests; CI/Sigrid gates vóór merge; schone, traceerbare historiek; beschermt `main` | Merge conflicten bij langlevende branches; trager dan directe commits | **Start hier:** Klein team met vaste sprintcadans. |
| **Trunk-Based** *(Advanced)* | Snelle integratie & feedback; minimale merge-schuld; ideaal voor CI/CD pipelines | Vereist Feature Flags en sterke geautomatiseerde tests; hoger risico om `main` te breken | **Scale up:** Hoge CI-maturiteit en dagelijkse deploys. |
| **Fork + PR** *(External)* | Veilig voor externe bijdragers; geen schrijfrechten op hoofdrepo nodig; strikte review gating | Overhead voor interne teams; complex sync-proces; gefragmenteerde historiek | **External:** Open source of bijdragers van buitenaf. |

> **Agile Mindset:** Start met *Feature Branches*. Experimenteer, inspecteer en pas aan (*Inspect and Adapt*) zodra het team groeit.

### Branching Regels: Protect Main

* **Protect Main Branch:** Directe pushes naar `main` zijn geblokkeerd. Wijzigingen komen **uitsluitend via Pull Requests (PR's)** binnen.
* **Quality Gates Required:** PR's moeten slagen voor CI *(tests, build)*, Sigrid-checks en minimaal 1 approval hebben.
* **Keep PRs Small:** Mik op maximaal $300$ **aangepaste regels code (LOC)**. Kleinere wijzigingen zijn sneller te reviewen en minder risicovol.
* **Use Draft PRs:** Open vroeg een *Draft PR* om alvast feedback te krijgen op je aanpak voordat de implementatie helemaal af is.
* **Short-Lived Branches:** Houd feature branches kort (**1–2 dagen**) om complexe merge-conflicten te voorkomen.

> **Praktijkregel (Bad Practice):** *"Ik heb de nieuwe betalingsmodule lokaal getest en push deze 5 commits direct naar `main` om tijd te besparen."*
> Directe pushes omzeilen de verplichte code review en CI/CD-checks. Maak altijd een aparte branch en PR aan.

---

## 3. Stappenplan: Van Branch tot Merge

### High-Level Cyclus & Branch Visualisatie

```text
       feature/login       ●─────────●─────────●   (2. Feature Work: Small atomic commits)
                          /                     \
main  ─────────●─────────●───────────●───────────● (3. Merge Back: Squash Merge PR)
             (C1)      (C2)        (C3)         (M)
                     1. Diverge
```

| Fase | Actie | Commando / Actie op GitHub |
| :--- | :--- | :--- |
| **1. Diverge** | Nieuwe feature branch aftakken van `main` | `git switch -c feature/login` *(of `git checkout -b feature/login`)* |
| **2. Feature Work** | Code wijzigen, status bekijken, stagen & committen | `git status` → `git add .` → `git commit -m "feat: add login (#123)"` |
| **3. Push** | Branch uploaden naar remote + tracking instellen | `git push -u origin feature/login` |
| **4. Merge Back** | PR openen, review afronden & mergen | **Squash and Merge** via GitHub PR *(combineert commits tot één schone commit op `main`)* |

### De 6 Stappen in de Terminal

```bash
# 1. Select Branch (maak een nieuwe branch; commit nooit direct op main)
git branch                          # Toon huidige branches
git switch -c feature/login         # Nieuwe syntax (aanbevolen)
git checkout -b feature/login       # Legacy syntax

# 2. Change Code
# Bewerk bestanden in je IDE. Houd wijzigingen gefocust op één logische taak.

# 3. Stage Changes (status bekijken, toevoegen of unstagen)
git status
git add .
git restore --staged config.js      # Bestand terug uit staging halen

# 4. Commit (beschrijvende message met ticketnummer)
git commit -m "feat: add login route (#123)"

# 5. Push (stel upstream in bij eerste push)
git push -u origin feature/login

# 6. Merge (CLI fallback — geef altijd de voorkeur aan een GitHub PR)
git checkout main
git merge feature/login
```

---

## 4. Commit Standaarden: Atomic Commits & Messages

> **Kernprincipe:** *"One logical change = One commit"* & *"Explain the WHAT and WHY"*

### Waarom Atomic Commits?

* **Makkelijker terugdraaien (`revert` / `rollback`)** als er iets breekt, zonder onbedoelde neveneffecten.
* **Duidelijkere historiek** tijdens code reviews.
* **Maakt `cherry-picking` mogelijk** voor specifieke hotfixes.
* **Isoleert bugs** tot één specifieke wijziging.

### Conventional Commits & Kwaliteitscheck

Gebruik een vaste prefix (`feat:`, `fix:`, `chore:`, `docs:`, `refactor:`) en verwijs naar het bijbehorende issue-nummer.

| Voorbeeld Commit Message | Beoordeling | Uitleg |
| :--- | :--- | :--- |
| `Fix bug` / `Update` / `WIP` | **Slecht** | Veel te vaag; maakt het onmogelijk om de historiek te begrijpen of gericht terug te draaien. |
| `Fix bug in user module` | **Slecht** | Te vaag: er ontbreekt context *(welke bug?)* en er is geen ticket-referentie. |
| `Login form added; fixed typo; bumped version` | **Slecht** | Niet atomair: combineert ongerelateerde wijzigingen (*feature*, *fix* en *chore*) in één commit. |
| `feat: add login route (#123)` | **Goed** | Specifiek, volgt Conventional Commits, bevat één logische wijziging en linkt naar het issue. |
| `fix: resolve null pointer on checkout (#145)` | **Goed** | Beschrijft exact wat er opgelost is en koppelt direct aan het ticket. |

---

## 5. Pull Request Lifecycle, Code Reviews & Approvals

### De Pull Request Journey

```text
┌──────────────┐    ┌──────────────┐    ┌──────────────┐    ┌──────────────┐    ┌──────────────┐
│  1. Branch   │    │  2. Open PR  │    │  3. Checks   │    │  4. Review   │    │   5. Merge   │
│              │───▶│              │───▶│  [Gate: CI]  │───▶│ [Loop: Fdbk] │───▶│              │
│ feature/login│    │ Title & Desc │    │ Auto-assign  │    │ Fix comments │    │Squash & Merge│
│ Small scope  │    │  Fixes #123  │    │ CI + Sigrid  │    │ Push -> Rerun│    │Delete Branch │
└──────────────┘    └──────────────┘    └──────────────┘    └──────────────┘    └──────────────┘
```

### Verplichte Quality Gates & Repo Settings

| Onderdeel | Vereiste / Instelling | Detail |
| :--- | :--- | :--- |
| **GitHub Actions Green** | Verplichte Status Check | Build, tests, linting en security scan zijn geslaagd. |
| **Sigrid CI Target Met** | Verplichte Status Check | Maintainability score is stabiel of verbeterd; nieuwe risico's zijn getrieerd. |
| **Peer Approval** | `Require 1-2 approvals` | Minimaal 1 tot 2 vereiste reviewers hebben de wijzigingen goedgekeurd. |
| **Stale Approvals** | `Dismiss on new push` | Bestaande goedkeuringen vervallen automatisch zodra er nieuwe code wordt gepusht. |
| **CODEOWNERS** | `Auto-assign experts` | Wijst automatisch de juiste domeinexperts toe als reviewer. |
| **Definition of Done** | Handmatige controle | Tests toegevoegd, documentatie bijgewerkt en Acceptance Criteria (AC) geverifieerd. |

### GitHub Code Reviews: Rollen & Etiquette

> **Golden Rule:** Wees specifiek, constructief en vriendelijk. Bekritiseer de code, niet de persoon, en bied waar mogelijk concrete alternatieven aan.

| De Auteur *(Before Review)* | De Reviewer *(During Review)* | Team Etiquette *(Team Norms)* |
| :--- | :--- | :--- |
| **Keep it Small:** Mik op $<300$ regels per PR. | **Solves the Problem?** Lost de code daadwerkelijk de bug op of implementeert het de feature? | **Review Promptly:** Probeer binnen **24 uur** te reviewen om je team te deblokkeren. |
| **Context is King:** Link het issue (`Fixes #123`), leg uit *waarom* je iets wijzigt en voeg screenshots toe bij UI-werk. | **Tests & Coverage:** Zijn er tests toegevoegd en dekken ze ook *edge cases*? | **Be Constructive:** Gebruik *"Wij"* in plaats van *"Jij"* en maak duidelijk of iets blokkerend is. |
| **Self-Review First:** Controleer je eigen diff op typo's en debug-logs vóór je reviewers uitnodigt. | **Safety & Security:** Geen secrets gecommit? Input-validatie aanwezig? Sigrid CI geslaagd? | **Re-review Etiquette:** Auteurs beantwoorden elke thread en klikken pas op *Resolve* na het fixen. |
| **Draft PRs:** Open vroeg als *Draft* voor vroege feedback op architectuur of aanpak. | **Readability:** Zijn variabelenamen duidelijk en is de logica goed onderhoudbaar? | **Escalation:** Blijft er onenigheid? Betrek de **Scrum Master** of een **CODEOWNER** om te bemiddelen. |

### Commentaar-types & Voorbeeld

| Type | Prefix / Status | Betekenis |
| :--- | :--- | :--- |
| **Blocking** | `MUST FIX` / *Request Changes* | Defecten, security-risico's, ontbrekende tests of ontwerpfouten. Blokkeert goedkeuring. |
| **Suggestion** | `Nit:` / *Suggested Change* | Stijl, naamgeving of kleine refactorings. Niet-blokkerend; toepasbaar met één klik in GitHub. |
| **Question** | `Question:` / *Clarify* | Vraag naar intentie of randvoorwaarden voordat je oordeelt. |

```typescript
// Code in review (src/auth/AuthController.ts)
async login(req: Request, res: Response) {
  const { email, password } = req.body;
  if (password.length < 6) return res.status(400).send("Bad password");
  const user = await AuthService.validate(email, password);
}
```

* **Slecht commentaar:** *"Dit is slecht geschreven, fix dit."*
* **Goed commentaar:** *"We missen hier input-validatie op `email`. Kunnen we een standaard validator gebruiken?"*
* **Suggested Change (in GitHub PR):**
  ```diff
  - const user = getUser();
  + const user = await getUser(id);
  + if (!user) throw new Error('404');
  ```

### Merge Strategieën

| Strategie | Werking | Wanneer gebruiken? |
| :--- | :--- | :--- |
| **Squash and Merge** *(Aanbevolen)* | Combineert alle commits uit de PR tot één enkele commit op `main`. | Standaardkeuze voor alle feature- en bugfix-PR's; houdt `main` overzichtelijk. |
| **Create Merge Commit** | Behoudt de volledige gedetailleerde commit-historiek van de branch. | Alleen bij zeer grote of complexe releases waarbij elke tussenstap bewaard moet blijven. |
| **Rebase and Merge** | Plaatst alle commits lineair bovenop `main` zonder merge commit. | Alleen voor ervaren gebruikers; herschrijft commit-hashes. |

---

## 6. Troubleshooting: Merge Conflicten Oplossen

Een merge conflict ontstaat wanneer **exact dezelfde regels in hetzelfde bestand** verschillend zijn aangepast in twee branches.

### In 3 Stappen Oplossen

| Stap | Actie | Commando / Handeling |
| :--- | :--- | :--- |
| **1. Bekijk conflicten** | Lijst bestanden met conflicten op | `git diff --name-only --diff-filter=U` *(en `git diff <bestand>`)* |
| **2. Open & Bewerk** | Kies de juiste code en verwijder markers | Verwijder `<<<<<<<`, `=======` en `>>>>>>>` in je editor *(VS Code)* |
| **3. Stage & Commit** | Rond de merge af | `git add <bestand>` → `git commit -m "Merge branch 'feature/new-design'"` |

```javascript
// Voorbeeld van conflict-markers in src/components/Button.js:
<<<<<<< HEAD                  // Jouw huidige wijzigingen (Current changes)
const buttonColor = 'blue';
=======                       // Scheidingslijn (Divider)
const buttonColor = 'red';
>>>>>>> feature/new-design    // Binnenkomende wijzigingen (Incoming changes)
```

> **Pro Tip:** Voer regelmatig `git pull origin main` uit binnen je feature branch om conflicten vroeg op te sporen en klein te houden.

### Hands-on Oefening: Zelf een Merge Conflict Oplossen (10 min)

```bash
# 1. Maak twee branches vanaf main
git checkout -b feature/a main
git checkout -b feature/b main

# 2. Pas regel 1 aan op feature/a
git checkout feature/a
echo "Hello from A" > README.md
git commit -am "Update readme A"

# 3. Pas dezelfde regel anders aan op feature/b
git checkout feature/b
echo "Hello from B" > README.md
git commit -am "Update readme B"

# 4. Merge eerst A (slaagt), daarna B (CONFLICT!)
git checkout main
git merge feature/a
git merge feature/b

# 5. Open README.md, kies de juiste versie, verwijder de markers (<<<<, ====, >>>>),
#    en rond af met: git add README.md && git commit
```

---

## 7. Advanced Git: Cherry-picking, Tags & `.gitignore`

### Cherry-picking (Specifieke Commit Overzetten)

Met `cherry-pick` kopieer je **één enkele commit** van een andere branch naar je huidige branch zonder de volledige branch te mergen.

```bash
git log --oneline               # 1. Zoek de commit hash (bv. a1b2c3d)
git cherry-pick a1b2c3d         # 2. Pas de commit toe op je huidige branch

# Bij een conflict tijdens cherry-pick:
git add .
git cherry-pick --continue      # Of breek af met: git cherry-pick --abort
```

### Git Tags (Releases & Versioning)

```bash
git tag -a v1.2.0 -m "Release 1.2.0"    # Geannoteerde release-tag aanmaken
git push origin v1.2.0                  # Eén specifieke tag pushen
git push origin --tags                  # Alle lokale tags pushen
```

> **Pro Tip:** Koppel in GitHub altijd **Release Notes** aan je tags om wijzigingen helder te communiceren.

### `.gitignore` Spiekbriefje

Plaats in de **root** van je repository (zonder `.txt`-extensie):

```gitignore
# Commentaar
node_modules/       # Dependencies negeren (altijd eindigen met / voor mappen)
dist/               # Build outputs negeren
.env                # Secrets & lokale omgevingsvariabelen negeren
```

**Bestand dat al tracked is alsnog uit Git verwijderen *(maar lokaal behouden)*:**

```bash
git rm --cached .env
```

> **Security Warning:** Commit **nooit** wachtwoorden, API-sleutels of tokens naar Git. Gebruik **GitHub Actions Secrets** voor CI/CD en een genegeerd `.env`-bestand lokaal.

---

## 8. Essentiële Git Commando's & Naslagwerken

| Categorie | Actie | Commando |
| :--- | :--- | :--- |
| **Setup & Status** | Status van bestanden bekijken | `git status` |
| **Setup & Status** | Commit-historiek als compacte grafiek tonen | `git log --oneline --graph --decorate --all` |
| **Changes** | Eén bestand stagen | `git add <file>` |
| **Changes** | Alle gewijzigde bestanden stagen | `git add .` |
| **Changes** | Gestagede wijzigingen committen | `git commit -m "feat: message"` |
| **Changes** | Bestand unstagen *(uit staging halen)* | `git restore --staged <file>` |
| **Branches & Sync** | Lokale branches bekijken | `git branch` |
| **Branches & Sync** | Nieuwe branch maken & wisselen | `git switch -c <branch>` *(of `git checkout -b <branch>`)* |
| **Branches & Sync** | Wisselen naar bestaande branch | `git switch <branch>` *(of `git checkout <branch>`)* |
| **Branches & Sync** | Nieuwe branch pushen + tracking instellen | `git push -u origin <branch>` |
| **Branches & Sync** | Laatste wijzigingen van `main` binnenhalen | `git pull origin main` |
| **Troubleshooting** | Bestanden met merge-conflict oplijsten | `git diff --name-only --diff-filter=U` |
| **Troubleshooting** | Eén specifieke commit overzetten | `git cherry-pick <hash>` |
| **Releases & Config** | Geannoteerde release-tag aanmaken | `git tag -a v1.2.0 -m "Release 1.2.0"` |
| **Releases & Config** | Bestand uit Git-tracking halen *(lokaal behouden)* | `git rm --cached <file>` |

### Aanbevolen Naslagwerken

* **Official Git Documentation:** Het definitieve referentiehandboek voor alle Git-commando's — [git-scm.com/doc](https://git-scm.com/doc)
* **Pro Git Book:** Gratis, uitgebreid boek van basisprincipes tot interne werking — [git-scm.com/book](https://git-scm.com/book/en/v2)
* **GitHub Flow Guide:** Best practices voor branches en Pull Requests op GitHub — [docs.github.com](https://docs.github.com/en/get-started/using-github/github-flow)