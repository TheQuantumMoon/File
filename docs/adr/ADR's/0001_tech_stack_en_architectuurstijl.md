# ADR-0001: Tech stack (React, .NET 10, PostgreSQL) & Desktop-first SPA

* **Status:** Accepted
* **Datum:** 2026-11-17
* **Beslissers:** Rintjo, Arnout, Rowald, Adel
* **Gerelateerd Issue:** #3

---

## Context and Problem Statement

Voor het HWT Centraal Data & Metadata Platform moeten onderzoekers op kantoor (en van thuis uit) grote hoeveelheden labo- en monitoringdata kunnen importeren, doorzoeken en exporteren. Aanvankelijk werd een mobiele offline-first PWA (`IndexedDB`) overwogen voor veldwerk, en werd intern kort gediscussieerd over een desktop-app (WPF). Uit de klantantwoorden van Dorien (vraag 4.6 & 6.1) blijkt echter dat data-invoer altijd achteraf op kantoor gebeurt via Excel, en opleidingscoördinator Luc Vervoort stelde expliciet een **React frontend, .NET backend en REST API** verplicht. Welke architectuurstijl en technologiestack leggen we definitief vast?

---

## Decision Drivers

* **Opleidingsvereisten:** Verplichte scheiding tussen een React-frontend en een .NET Web API via REST (bevestigd door Luc Vervoort).
* **Klantworkflow:** Invoer gebeurt achteraf op kantoor via desktopbrowsers, en de applicatie moet ook van thuis uit bereikbaar zijn zonder VPN/HoGent-netwerkbeperkingen.
* **Ontwikkelsnelheid & Sigrid CI:** Volledige teamervaring met TypeScript/React, C# (.NET 10) en PostgreSQL minimaliseert opstartrisico's tijdens de projectweek.

---

## Considered Options

1. **Desktop-first React SPA (TypeScript + Tailwind) + C# .NET 10 REST API + PostgreSQL**
2. **Offline-first Progressive Web App (PWA) met IndexedDB + .NET 10 Web API + PostgreSQL**
3. **Desktop applicatie in C# WPF + directe databaseconnectie of REST API**

---

## Decision Outcome

**Gekozen optie:** **Optie 1 — Desktop-first React SPA + C# .NET 10 REST API + PostgreSQL**, omdat deze stack volledig voldoet aan de verplichte architectuurkaders van de opleiding, van thuis en op kantoor in elke browser werkt zonder installatie, en alle onnodige complexiteit rond offline synchronisatie (`IndexedDB` en conflictresolutie) wegneemt.

### Consequences

* **Positief:**
  * 100% conform de vereisten voor het opleidingsonderdeel en directe aansluiting op het dagelijkse kantoorgebruik van HWT-onderzoekers.
  * Geen complexe offline-synchronisatiewachtrijen of Service Workers te bouwen en te testen.
  * Strakke scheiding van verantwoordelijkheden (DTO's in .NET 10, type-veilige componenten in React/TypeScript) wat een hoge onderhoudbaarheidsscore in Sigrid CI ondersteunt.
* **Negatief / Trade-offs:**
  * Onderzoekers kunnen in het veld geen live metingen rechtstreeks in de app invoeren zonder internetverbinding (blijft op papier of in Excel zoals gevraagd).
  * Vereist het opzetten en onderhouden van zowel een frontend- als een backend-project met CORS- en API-contractafstemming.