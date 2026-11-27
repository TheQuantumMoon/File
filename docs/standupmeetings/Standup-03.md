# Stand-up Meeting – Dag 3

**Datum:** 25 november 2026  
**Locatie:** Lokaal MERC1.024  
**Aanwezigen:** Rowald, Adel, Rintjo, Arnout *(met korte aansluiting van docent Wim)*

---

## Algemene afspraken

* **Tussentijdse check-in:** Kort na de middagpauze houden we een korte bespreking om elkaar duidelijk op de hoogte te brengen van onze huidige status en waar iedereen precies mee bezig is.
* **Git-workflow (Pull Requests):** We gaan vaker en regelmatiger (kleinere) Pull Requests aanmaken om sneller te kunnen integreren.

---

## Reflectie op Dag 2

De meeting met de klant bracht inhoudelijk minder nieuwe inzichten dan gehoopt, al is er nu wel meer duidelijkheid over de verschillende gebruikers en locaties die in de data voorkomen. Verder verliep de dag vlot: we liggen goed op koers en hebben er vertrouwen in dat we aan het einde van de week een werkend geheel kunnen opleveren.

---

## Voortgang per teamlid (Gisteren)

* **Rowald**
  * **Status:** Focus van gisteren is goed gelukt.
  * **Backend & Authenticatie:** Adel ondersteund bij het opzetten van Entity Framework (EF) en verder gewerkt aan de Identity Server. Gebruikers kunnen nu via de API worden aangemaakt en de rollen (*Student*, *Onderzoeker* en *Admin*) zijn ingericht.
  * **Persoonlijk aandachtspunt:** Wil bewuster omgaan met de communicatie binnen het team en rustiger spreken om minder over zijn woorden te struikelen.

* **Adel**
  * **Status:** Focus van gisteren is grotendeels gelukt.
  * **Backend & Database:** Na een opstartprobleem door het werken in de verkeerde IDE is alles netjes rechtgezet. Meerdere klassen voor Entity Framework opgezet en succesvol getest via Postman.

* **Rintjo**
  * **Status:** Focus van gisteren bijna volledig behaald.
  * **Klantcontact (PO-meeting):** De meeting met de klant is goed verlopen (wel zonder de voorbereide mockup wegens technische problemen). Rintjo heeft de begeleiding van het gesprek op zich genomen en de transcriptie gedeeld met de andere groepen.
  * **Frontend & Koppeling:** Verder gewerkt aan de authenticatie, routebeveiliging en rolbadges in de UI; dit is zonder actieve backend getest en werkt naar behoren. Daarnaast de connectie en poortinstellingen richting de backend in orde gemaakt.

* **Arnout**
  * **Status:** Focus van gisteren deels afgerond.
  * **Backend (Import & Export):** De uploadfunctionaliteit voor Excel-bestanden via de API staat klaar. Daarnaast een functionaliteit gebouwd die een gestyled Excel-template in C# genereert en laat downloaden, waarin alle projectinformatie ingevuld kan worden.

---

## Focus van de dag

* **Algemeen (Team):**
  * De afzonderlijke onderdelen van elk teamlid samenbrengen tot één coherent en werkend geheel.
  * Tests schrijven voor onze individuele code.
* **Rowald:**
  * Samen met Rintjo de Identity Server en de frontend met elkaar verbinden.
  * Verder uitwerken hoe de koppeling met **CKAN** verloopt en hoe we deze integreren in het project.
* **Adel:**
  * Samen met Rowald verder werken aan de CRUD-flow en deze integreren in de frontend.
  * Unit tests schrijven en vaker werken met kleinere Pull Requests.
  * De Sigrid-testresultaten analyseren en de bevindingen delen met de groep.
* **Rintjo:**
  * De inlogflow tussen frontend en backend aan elkaar koppelen.
  * Alle documentatie in de repository herbekijken en bijwerken.
  * Een start maken met de uploadfunctionaliteit voor bestanden in de frontend.
* **Arnout:**
  * In de backend de geüploade bestanden via de API parsen en omzetten naar getypeerde C#-klassen (inclusief foutafhandeling), zodat deze via Entity Framework in de database opgeslagen kunnen worden.
  * *Indien tijd over:* Meewerken aan de React-frontend voor de overzichtspagina van de metingen.
