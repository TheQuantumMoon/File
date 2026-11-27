---
name: Refactoring & Tech Debt
about: Verbeter de codekwaliteit, onderhoudbaarheid of Sigrid-score zonder functionele wijzigingen.
title: '[REF] '
labels: 'refactor'
assignees: ''
---

### Aanleiding & Huidige Situatie
*Welk onderdeel of bestand (`pad/naar/bestand`) moet worden verbeterd en waarom (bv. Sigrid CI bevinding, duplicatie, hoge complexiteit)?*

---

### Gewenste Verbetering & Aanpak
*Hoe lossen we dit structureel op zonder het bestaande gedrag te breken?*
- [ ] Bestaande tests (of characterization tests) valideren vóór de refactoring
- [ ] Code opsplitsen / vereenvoudigen volgens teamstandaarden
- [ ] Eventuele Sigrid- of linter-waarschuwingen verhelpen

---

### Definition of Done (DoD) Checklist
- [ ] Het functionele gedrag is ongewijzigd gebleven (alle bestaande tests slagen).
- [ ] Nieuwe of bijgewerkte unit tests dekken de gerefactorde code.
- [ ] Sigrid CI en GitHub Actions status checks zijn groen.