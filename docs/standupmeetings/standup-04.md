# Stand-up Meeting – Dag 4

**Datum:** 26 november 2026  
**Locatie:** Lokaal MERC1.024  
**Aanwezigen:** Rowald, Adel, Rintjo, Arnout

## Algemene afspraken

* **Git-workflow (Commits):** De strikte *naming convention* voor commits zorgt momenteel voor te veel vertraging en problemen. Rintjo schakelt deze check uit; het volledige team gaat hiermee akkoord.
* **Middagpauze:** De pauze loopt strikt van **12:00 tot 13:00 uur**. Iedereen wordt om 13:00 uur weer effectief op zijn plek verwacht.

## Reflectie op Dag 3

De dag is over het algemeen goed verlopen. Docent Ken is langsgeweest en heeft ons waardevolle tips gegeven. We hebben gemerkt dat we tot nu toe veel tijd hebben geïnvesteerd in onderdelen die niet de hoogste klantwaarde opleveren. Vanaf vandaag verleggen we onze focus bewust naar features die direct meer meerwaarde bieden voor de klant.

## Voortgang per teamlid (Gisteren)

* **Rowald**
  * **Status:** Focus van gisteren deels afgewerkt.
  * **Authenticatie & Identity Server:** De communicatie tussen de Identity Server en de frontend is succesvol opgezet. Wel heeft dit onderdeel erg veel tijd gekost en geeft Rowald aan last te hebben van een *sunk cost fallacy* (moeite om het los te laten terwijl er al veel tijd in zit), zeker omdat het inloggen met meerdere gebruikersrollen momenteel niet de hoogste klantwaarde heeft.
  * **CKAN:** Aan de implementatie van CKAN is nog niet toegekomen.

* **Adel**
  * **Status:** Focus van gisteren is goed verlopen.
  * **Backend & Kwaliteit:** De CRUD-flow is volledig afgewerkt en er zijn unit tests geschreven voor de services, waarbij ook rekening is gehouden met randgevallen (*edge cases*).
  * **Code-analyse:** De Sigrid-scores zijn nog niet geanalyseerd; dit schuift door naar vandaag.

* **Rintjo**
  * **Status:** Focus van gisteren deels afgewerkt.
  * **Documentatie & Frontend:** Alle documentatie in de repository is herbekeken en bijgewerkt. Daarnaast is de upload- en downloadfunctionaliteit in de frontend deels gerealiseerd en wordt er nog verder gewerkt aan de inlogflow tussen frontend en backend.

* **Arnout**
  * **Status:** Focus van gisteren niet behaald.
  * **Planning:** Door taken en verplichtingen buiten dit project is er minder focus geweest en slechts een klein deel afgewerkt. Dit wordt vandaag actief ingehaald.

## Focus van de dag

* **Rowald:**
  * Werken aan een beheerpagina in de frontend waar gebruikers aangemaakt en verwijderd kunnen worden, en waar rollen toegekend of gewijzigd kunnen worden.

* **Adel:**
  * Unit tests schrijven voor alle overige onderdelen in de backend.
  * De Sigrid-scores analyseren en de bevindingen delen met de groep.
  * Samen met Arnout de API-laag koppelen aan de persistentielaag.

* **Rintjo:**
  * Algemeen verder werken aan de frontend, met specifieke focus op de import- en exportfunctionaliteit.
  * Zorgen dat alle teams hun wachtwoord voor de **Nutanix-server** ontvangen en hierover communiceren met de verantwoordelijke per team.

* **Arnout:**
  * In de backend de geüploade bestanden via de API parsen en omzetten naar getypeerde C#-klassen (inclusief foutafhandeling), zodat deze via Entity Framework in de database opgeslagen kunnen worden.
  * Samen met Adel de API-laag koppelen aan de persistentielaag.
  * *Indien tijd over:* Meewerken aan de React-frontend voor de overzichtspagina van de metingen.