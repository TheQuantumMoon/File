# Frontend — HWT Centraal Data & Metadata Platform (PW2-03)

Single Page Application (SPA) gebouwd met **React**, **TypeScript**, **Vite** en **Tailwind CSS**.

## Vereisten
- [Node.js](https://nodejs.org/) (v20 LTS of hoger)
- [Yarn](https://yarnpkg.com/) (`corepack enable` of `npm install -g yarn`)
- [.NET 10 SDK](https://dotnet.microsoft.com/) (indien je ook de backend lokaal meedraait)

## Lokale Setup & Opstarten
1. Open een terminal in de map `/frontend`.
2. Kopieer `.env.example` naar `.env` (standaard ingesteld op `https://localhost:7019/api`):
   ```bash
   cp .env.example .env
   ```
3. Installeer de dependencies en start de ontwikkelserver:
   ```bash
   yarn install
   yarn dev
   ```
4. Open vervolgens `http://localhost:5173/login` in je browser.

## Kwaliteitscontrole & Geautomatiseerde Tests
Draai vanuit `/frontend` onderstaande commando's vóór elke commit of Pull Request:
```bash
yarn lint   # ESLint controle
yarn test   # Vitest unit- en routetests
yarn build  # TypeScript typecheck & productiebuild
```

## Handmatig testen in de browser (zonder actieve .NET 10 backend)
Zolang de .NET 10 backend niet lokaal draait, stuurt `ProtectedRoute` niet-ingelogde bezoekers automatisch door naar `/login` en toont het loginformulier een netwerkfoutmelding bij het verzenden.

Om de ingelogde schermen, rol-badges en routebeveiliging per rol (`Beheerder`, `Onderzoeker`, `Student/Gast`) toch direct visueel te testen:
1. Start de frontend met `yarn dev` en open `http://localhost:5173/login`.
2. Open **DevTools (`F12`) → Console**.
3. Plak één van onderstaande snippets en druk op **Enter**:

**Testen als Beheerder (volledige toegang, paarse badge):**
```js
localStorage.setItem('hwt_token', 'test-token');
localStorage.setItem('hwt_user', JSON.stringify({ email: 'beheerder@hogent.be', role: 'Beheerder' }));
location.href = '/';
```

**Testen als Onderzoeker (toegang tot `/import`, blauwe badge):**
```js
localStorage.setItem('hwt_token', 'test-token');
localStorage.setItem('hwt_user', JSON.stringify({ email: 'onderzoeker@hogent.be', role: 'Onderzoeker' }));
location.href = '/';
```

**Testen als Student/Gast (alleen lezen, `/import` geblokkeerd, grijze badge):**
```js
localStorage.setItem('hwt_token', 'test-token');
localStorage.setItem('hwt_user', JSON.stringify({ email: 'student@hogent.be', role: 'Student/Gast' }));
location.href = '/';
```

Klik rechtsboven in de applicatie op **Uitloggen** om de sessie weer te wissen en terug te keren naar `/login`.

## Backend API-koppeling (.NET 10)
De frontend verwacht standaard de backend op `https://localhost:7019` (instelbaar via `VITE_API_BASE_URL=https://localhost:7019/api` in `frontend/.env`).

Start de backend vanuit `/backend/HWT.Api` met het HTTPS-profiel (zodat poort `5173` vrij blijft voor Vite):
```bash
dotnet dev-certs https --trust   # eenmalig om het lokale dev-certificaat te vertrouwen
dotnet run --launch-profile https
```

### Gekoppelde endpoints
- **Authenticatie:** `POST /api/auth/login` (verwacht `{ token, user: { email, role } }`)
- **Excel-template (fysicochemisch):** `GET /templates/physicochemical` (downloadt `importtemplate_fysicochemisch.xlsx` met tabblad `Import_Data`)
- **Excel-template (biologisch):** `GET /templates/biological` (downloadt `importtemplate_biologisch.xlsx` met tabblad `Import_Data`)