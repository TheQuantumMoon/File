---
name: Chore & Config
about: Onderhoudstaken, CI/CD-pipelines, dependencies, repo-configuratie of tooling.
title: '[CHORE] '
labels: 'chore'
assignees: ''
---

### Beschrijving van de Taak
*Welke technische onderhoudstaak of configuratiewijziging moet worden uitgevoerd?*

---

### Concrete Actiepunten
- [ ] Configuratiebestand / workflow / dependency aanpassen
- [ ] Lokaal en in CI testen of de pipeline foutloos draait
- [ ] Impact op andere teamleden documenteren (indien nieuwe `.env`-variabelen of setup-stappen nodig zijn)

---

### Definition of Done (DoD) Checklist
- [ ] Alle CI/CD-pipelines (GitHub Actions & Sigrid CI) slagen zonder fouten.
- [ ] Geen secrets of gevoelige gegevens gecommit in de repository.
- [ ] Eventuele setup-instructies in `README.md` zijn bijgewerkt.