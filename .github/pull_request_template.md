- [ ] **Naamgeving:** PR-titel volgt `[FEAT] / [FIX] / [DOC] / [REF] / [CHORE] Korte omschrijving (#<nr>)`
- [ ] **Koppeling:** Beschrijving bevat `Closes #<nr>` of `Fixes #<nr>`

##  Beschrijving van de wijziging
*Beschrijf kort wat deze Pull Request oplost of toevoegt (verwijs naar het issue, bijv. `Fixes #1`).*

- **Gerelateerd Issue:** #

---

##  Definition of Done (DoD) Checklist
*De auteur en reviewer moeten deze checklist langslopen en afvinken vóór de merge.*

###  Code & Kwaliteit
- [ ] De code is klein gehouden ($\le 400$ regels)
- [ ] Atomaire commits zijn gebruikt.
- [ ] Alle unit- en integratietests zijn toegevoegd of bijgewerkt en slagen.
- [ ] De code is lokaal getest en werkt naar behoren.

###  CI & Pipelines
- [ ] De GitHub Actions status checks (Build & Tests) zijn **groen**.
- [ ] De **Sigrid CI** kwaliteitsanalyse is geslaagd (geen onacceptabele risico's/degradatie).
- [ ] Er zijn geen secrets (wachtwoorden, tokens) hardcoded gecommit.

###  Documentatie & Review
- [ ] Relevante documentatie (zoals API-endpoints of `README`) is bijgewerkt waar nodig is.
- [ ] Minimaal één teamlid heeft deze PR gereviewd en goedgekeurd (*Approve*).