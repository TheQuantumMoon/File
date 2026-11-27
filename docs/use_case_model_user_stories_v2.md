# Use Case Model & User Stories (PW2-03) — Versie 2.0

> **Project:** HWT Centraal Data & Metadata Platform (Greenfield PW2-03)  
> **Laatst bijgewerkt:** 17 november 2026 (Herzien na klantfeedback van Dorien, Cornelis & Luc)  
> **Doel:** Overzicht van de actoren, het Use Case Diagram en de bijgewerkte User Stories (volgens INVEST en Gherkin `Given/When/Then`) gericht op centraal databeheer op kantoor, template-import, versiebeheer/audit logging, gecombineerde CSV-export en CKAN-integratie.

---

## 1. Use Case Diagram (Herzien)

Het onderstaande diagram toont de wisselwerking tussen de drie hoofdactoren (**HWT Onderzoeker op Kantoor**, **HWT Beheerder / Dorien** en **Student / Gastgebruiker**) en ons platform, inclusief de koppeling met externe systemen (**SharePoint/Teams** en **HOGENT CKAN**). De oorspronkelijke mobiele veldonderzoeker en multi-tenant externe organisaties zijn geschrapt op basis van de klantfeedback.

```mermaid
flowchart LR
    %% Actoren
    Onderzoeker((HWT Onderzoeker\nOp Kantoor))
    Admin((HWT Beheerder\nDorien))
    Gast((Student /\nGastgebruiker))
    CKAN_Sys[[HOGENT CKAN API\ncads.hogent.be / Docker]]

    %% Systeemgrens
    subgraph "HWT Centraal Data & Metadata Platform (React + .NET 10)"
        UC1([UC1: Inloggen via HOGENT SSO / Gastcode])
        UC2([UC2: Project & Metadata Registreren + SharePoint-link])
        UC3([UC3: Standaard Excel-Templates Importeren - Reeks P & DV_1])
        UC4([UC4: Biologische Tellingen & Finale MMIF Inladen])
        UC5([UC5: Data Explorer Filteren & Versies Raadplegen])
        UC6([UC6: Foutieve Meetwaarden Achteraf Corrigeren + Audit Log])
        UC7([UC7: Gecombineerde Data Exporteren naar CSV/Excel voor R & Python])
        UC8([UC8: Parameters, Basiseenheden & Gastcodes Beheren])
        UC9([UC9: Finale Dataset & Metadata Pushen naar CKAN])
    end

    %% Relaties Onderzoeker
    Onderzoeker --> UC1
    Onderzoeker --> UC2
    Onderzoeker --> UC3
    Onderzoeker --> UC4
    Onderzoeker --> UC5
    Onderzoeker --> UC6
    Onderzoeker --> UC7
    Onderzoeker --> UC9

    %% Relaties Admin (Dorien)
    Admin --> UC1
    Admin --> UC8
    Admin -. "heeft alle rechten van +\nmag data verwijderen" .-> Onderzoeker

    %% Relaties Gast / Student
    Gast --> UC1
    Gast --> UC5
    Gast --> UC7

    %% Relatie Externe CKAN Catalogus
    UC9 --> CKAN_Sys
```

---

## 2. Geprioriteerde User Stories (INVEST & Gherkin)

Op basis van de antwoorden van Dorien, Cornelis en Luc zijn de mobiele offline-invoer, automatische outlier-validatie en grafische in-app dashboards geschrapt. Hieronder staan de **8 herziene en nieuwe User Stories** die exact aansluiten bij de gevraagde workflow op kantoor.

---

### US1: Fysico-Chemische Excel-Templates Importeren (Prioriteit: Must | 5 SP)
* **Als** HWT-onderzoeker op kantoor,
* **Wil ik** onze ingevulde Excel-templates voor oppervlaktewatermonitoring (prioriteit: `P_1` en `P_2`) en waterkwaliteit (`DV_1`) inclusief historische data kunnen uploaden, waarbij het systeem de finale waarden uit het tabblad `Measurements` inleest,
* **Zodat** alle fysico-chemische meetresultaten uniform en centraal in de databank staan zonder dat tussenbewerkingen (zoals afzonderlijke replica's vóór het gemiddelde) voor verwarring zorgen.

**Acceptatiecriteria (Gherkin)**
```gherkin
Scenario: Succesvolle import van het finale tabblad 'Measurements' uit een P-bestand
  Given dat ik ben ingelogd als 'Onderzoeker' en het project 'P_1 (Oppervlaktewater Roeselare)' heb geselecteerd
  When ik het bestand 'P_1_2026_07_15_Resultaten fysico-chemische stalen Roeselare.xlsx' upload en aanduid of het een 'Werkversie' of 'Finale versie' betreft
  Then leest de API uitsluitend de finale gemiddelde resultaten uit het tabblad 'Measurements' in (zoals het gemiddelde voor Nitraat NO3-N)
  And worden de originele locatiecodes (zoals 'COL8' en 'COL9' voor Babillebeek) ongewijzigd opgeslagen
  And koppelt het systeem de bronbestandsnaam en het versienummer aan deze import.
```

---

### US2: Biologische Tellingen & Finale MMIF-Score Inladen (Prioriteit: Must | 3 SP)
* **Als** biologisch onderzoeker,
* **Wil ik** de Excel-templates met biologische resultaten (`P_1_biologie` en `P_2_resultaten biologisch`) kunnen uploaden zodat zowel de tellingen van de organismen (uit tabblad `Data`) als de reeds in Excel berekende finale **MMIF-score** worden opgeslagen (met onderscheid tussen HoGent en Citizen Science),
* **Zodat** deze biologische data centraal klaarstaat om gecombineerd te worden met fysico-chemische data, zonder dat de database zelf complexe indexformules (`TAX`, `EPT`, `NST`, `SWD`, `MTS`) hoeft te herberekenen.

**Acceptatiecriteria (Gherkin)**
```gherkin
Scenario: Inladen van biologische tellingen en finale MMIF-index zonder tussenbewerkingen
  Given dat ik op de importpagina sta voor project 'P_2'
  When ik het bestand 'P_2_resultaten biologisch.xlsx' upload met bron 'HoGent' (of optioneel 'Citizen Science')
  Then slaat de backend alle ruwe tellingen per organisme uit het tabblad 'Data' op in de database
  And slaat de backend de finale MMIF-eindscore op bij de staalname, terwijl tussenberekeningen (TAX, EPT, NST, SWD, MTS) worden genegeerd.
```

---

### US3: Gecombineerde Data Filteren & Exporteren naar CSV/Excel (Prioriteit: Must | 5 SP)
* **Als** onderzoeker die data-analyses uitvoert in R, Python (Jupyter) of QGis,
* **Wil ik** in de Data Explorer kunnen filteren op **project, locatie, tijdstip, jaar, parameter en versie** en het resultaat met één klik exporteren naar een gestandaardiseerd *"Combined"* CSV- of Excel-bestand (zoals `P_2_monitoring_combined`),
* **Zodat** het tijdrovende en foutgevoelige manueel kopiëren van Excel naar CSV volledig verleden tijd is en iedereen altijd vertrekt van dezelfde, correcte dataset.

**Acceptatiecriteria (Gherkin)**
```gherkin
Scenario: Gecombineerde export van fysico-chemie en MMIF voor gebruik in R/Python
  Given dat ik in de 'Data Explorer' filter op project 'P_2', jaar '2026' en versie 'Finaal'
  When ik op 'Exporteer naar CSV (Combined)' klik
  Then genereert het systeem een uniform CSV-bestand waarin zowel de fysico-chemische parameters als de finale MMIF-scores voor de geselecteerde meetpunten en tijdstippen gecombineerd zijn
  And kan dit bestand zonder handmatige aanpassingen direct worden ingelezen in R, Python of QGis.
```

---

### US4: Project-Metadata & SharePoint-Links Beheren voor DV & Sensoren (Prioriteit: Must | 3 SP)
* **Als** onderzoeker bij uiteenlopende projecten (zoals mobiele waterzuivering `DV_2` of online sensoren),
* **Wil ik** de **metadata** van het project kunnen registreren (rechtstreeks of via het eerste metadata-tabblad van een Excel-bestand) én een link kunnen opslaan naar het bijbehorende ruwe bestand op SharePoint of MS Teams,
* **Zodat** collega's altijd een compleet overzicht hebben van alle lopende en historische projecten en direct het juiste bronbestand terugvinden, zonder dat afwijkende sensor- of waterzuiveringsdata rij per rij in een vast datamodel geperst hoeft te worden.

**Acceptatiecriteria (Gherkin)**
```gherkin
Scenario: Registreren van een waterzuiveringsproject met metadata-tabblad en SharePoint-link
  Given dat ik een nieuw project 'DV_2_waterzuivering' aanmaak
  When ik een Excel-bestand upload met een ingevuld eerste tabblad 'Metadata' en de SharePoint-URL naar de ruwe sensordata toevoeg
  Then slaat de applicatie alle projectmetadata (zoals projectcode, periode, parameters, verantwoordelijke) en de klikbare SharePoint-link doorzoekbaar op in de centrale catalogus.
```

---

### US5: Waarden Achteraf Corrigeren, Versiebeheer & Audit Trail (Prioriteit: Must | 3 SP)
* **Als** onderzoeker die tijdens de data-analyse in R of Python merkt dat er een foutieve waarde in het ingeladen bestand stond,
* **Wil ik** deze meetwaarde achteraf in de database kunnen aanpassen (ook bij projecten van collega's) waarbij het systeem elke aanpassing automatisch logt en onderscheid maakt tussen `Werkversies` en `Finale versies`,
* **Zodat** fouten gecorrigeerd kunnen worden zonder dat we het overzicht verliezen over wie wanneer welke waarde heeft gewijzigd.

**Acceptatiecriteria (Gherkin)**
```gherkin
Scenario: Onderzoeker corrigeert een foutieve meetwaarde met automatische wijzigingslogging
  Given dat ik als ingelogde onderzoeker een ingeladen meting van Chloride (2950 mg/l) bekijk in project 'P_1'
  When ik deze waarde corrigeer naar '295 mg/l' met als reden 'Typfout in labo-Excel gecorrigeerd na R-analyse'
  Then wordt de meetwaarde in de database bijgewerkt naar '295 mg/l'
  And schrijft de AuditTrailService automatisch een onwijzigbaar logrecord weg met mijn gebruikersnaam, tijdstip, oude waarde (2950), nieuwe waarde (295) en reden.
```

---

### US6: Kneedbaar Beheer van Parameters & Basiseenheden door Dorien (Prioriteit: Should | 3 SP)
* **Als** systeembeheerder (Dorien),
* **Wil ik** zonder tussenkomst van een programmeur nieuwe meetparameters, meettypes en hun vaste basiseenheid kunnen definiëren via de beheerinterface,
* **Zodat** de databank flexibel ('kneedbaar') meegroeit wanneer we in toekomstige projecten nieuwe stoffen of parameters gaan analyseren.

**Acceptatiecriteria (Gherkin)**
```gherkin
Scenario: Dorien voegt zelfstandig een nieuwe parameter met basiseenheid toe
  Given dat ik ben ingelogd met de rol 'Beheerder'
  When ik via 'Parameter Beheer' een nieuwe parameter 'Orthofosfaat' met code 'PO4_P', basiseenheid 'mg P/l' en categorie 'Fysico_Chemie' aanmaak
  Then wordt deze parameter direct opgeslagen in de database en herkend door de Excel-importmodule en de filterlijsten in de Data Explorer.
```

---

### US7: Rollen, HOGENT-Login & Tijdelijke Gasttoegang (Prioriteit: Must | 2 SP)
* **Als** beheerder of onderzoeker van HWT,
* **Wil ik** dat medewerkers inloggen met hun HOGENT-account en dat rechten strikt verdeeld zijn tussen **Beheerder** (alle rechten + verwijderen + gastcodes genereren), **Onderzoeker** (bekijken, uploaden, exporteren, waarden corrigeren, *niet* verwijderen) en **Student/Gast** (enkel lees- en exportrechten),
* **Zodat** niemand per ongeluk volledige datasets verwijdert en we tijdelijke kijkrechten kunnen geven aan studenten of externe partners.

**Acceptatiecriteria (Gherkin)**
```gherkin
Scenario: Onderzoeker kan data wijzigen maar niet verwijderen, Beheerder genereert gastcode
  Given dat ik ben ingelogd met de rol 'Onderzoeker'
  When ik een project of dataset bekijk
  Then kan ik bestanden importeren en metingen corrigeren, maar is de knop 'Dataset Verwijderen' enkel zichtbaar en uitvoerbaar voor een 'Beheerder'.
```

---

### US8: Finale Datasets & Metadata Pushen naar CKAN (Prioriteit: Could/Should | 3 SP)
* **Als** onderzoeker of projectverantwoordelijke,
* **Wil ik** een afgeronde ('Finale') dataset inclusief bijbehorende metadata vanuit onze applicatie kunnen exporteren of rechtstreeks pushen naar de centrale HOGENT **CKAN**-catalogus (`https://cads.hogent.be/metadata` of onze lokale CKAN Docker-testcontainer),
* **Zodat** we voldoen aan de Open Science doelstellingen van HOGENT en finale onderzoeksdata eenvoudig vindbaar en herbruikbaar wordt gesteld.

**Acceptatiecriteria (Gherkin)**
```gherkin
Scenario: Finale projectdata en metadata pushen naar de CKAN API
  Given dat een dataset van project 'P_2' de status 'FINAAL' heeft gekregen
  When ik op de knop 'Publiceer naar HOGENT CKAN' klik
  Then verstuurt onze .NET backend via de CKAN REST API (v2.9) de projectmetadata (package_create) en het gegenereerde Combined CSV-bestand (resource_create) naar de geconfigureerde CKAN-instantie
  And toont de applicatie de teruggekeerde CKAN-datasetlink bij het project.
```