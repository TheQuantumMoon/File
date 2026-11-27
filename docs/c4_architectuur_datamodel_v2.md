# C4 Architectuur, Datamodel & Ontwerpkeuzes – Versie 2.0 (Na Klantfeedback)

> **Project:** HWT Centraal Data & Metadata Platform (Greenfield PW2-03)
>
> **Laatst bijgewerkt:** 17 november 2026
>
> **Status:** Definitief ontwerp na Q&A-feedback van Dorien (HWT), dr. Cornelis Stal (CADS) en Luc Vervoort (Opleidingscoördinator).
>
> **Doel:** Gevalideerde C4-architectuur (React + C# .NET 10 REST API + PostgreSQL), aangepast 3NF-datamodel en sequentiediagrammen.

## 1. Gevalideerde Architecturale Uitgangspunten (Klantbesluiten)

Naar aanleiding van de antwoorden van HWT en CADS zijn onze oorspronkelijke aannames vervangen door **6 harde architecturale kaders**:

| Nr. | Onderwerp | Besluit Klant & Lector | Architecturale Impact | 
| ----- | ----- | ----- | ----- | 
| **K1** | **Gebruikslocatie & Invoer** | Invoer gebeurt **altijd achteraf op kantoor** via Excel/CSV-bestanden. Veldnotities gebeuren op papier of in Excel (vraag *2.5, 4.6*). | **Desktop-first React SPA** (bereikbaar vanop HoGent en van thuis). Geen offline PWA/`IndexedDB` nodig. | 
| **K2** | **Scope van Data-opslag (`P` vs. `DV`/Sensoren)** | Prioriteit ligt bij oppervlaktewater (`P_1`, `P_2`) en standaard waterkwaliteit (`DV_1`). Voor sterk wisselende waterzuiveringsprojecten (`DV_2`) en online sensoren wordt **enkel de metadata + een SharePoint-link** opgeslagen (vraag *1.3, 1.4, 2.2, 2.7, 6.6*). | Hybride opslag: gestructureerde meettabellen voor de 3 standaard templates + rijke metadata-opslag met externe bestandslinks voor afwijkende projecten. | 
| **K3** | **Geen Berekeningen of Grafieken in de App** | Geen in-app grafieken/dashboards (*4.1*), geen automatische outlier-detectie (*2.8*), geen eenheden-conversie (*2.9*) en geen MMIF/TAX/EPT-herberekening (*3.4, 8.3*). | Backend focust 100% op betrouwbare opslag van finale waarden (gemiddelden uit tabblad `Measurements`, tellingen uit `Data` + finale MMIF-score). | 
| **K4** | **R, Python & QGis via Gecombineerde CSV** | Elke onderzoeker werkt anders (R, Jupyter, QGis). Het grootste tijdsverlies zit in het manueel maken van gecombineerde CSV-bestanden (*1.1, 3.3, 8.4*). | Krachtige **Filter- & Export-engine** in .NET die fysico-chemie en biologie samenvoegt tot één gestandaardiseerde CSV. | 
| **K5** | **Samenwerking, Versiebeheer & Audit Trail** | Onderzoekers mogen elkaars projecten aanpassen en foutieve waarden achteraf corrigeren (*2.5, 2.8, 5.2*). Systeem beheert **werkversies én finale versies** (mail *Cornelis*). | Ingebouwde **Audit Trail (`WIJZIGING_LOG`)** bij elke cel-correctie + versiestatus (`WERKVERSIE` vs. `FINAAL`) per dataset. | 
| **K6** | **Tech Stack & CKAN-Integratie** | Verplichte stack: **React frontend + .NET backend + REST API** (*Luc*). Finale datasets en metadata kunnen worden gepusht naar **CKAN** (*Cornelis*). | Eigen .NET/React-infrastructuur voor dagelijks HWT-werk, aangevuld met een `CkanSyncService` richting de CKAN REST API (v2.9). | 

## 2. Level 1: System Context Diagram (C4)

Het bijgewerkte contextdiagram toont hoe de HWT-onderzoekers en beheerder (Dorien) op kantoor of van thuis werken met het platform, hoe SharePoint/Teams dient voor bronbestanden en hoe R/Python/QGis en CKAN worden gevoed.

```mermaid
flowchart TD
    %% Actoren
    Onderzoeker(("HWT Onderzoeker\n(Kantoor / Thuis)"))
    Beheerder(("HWT Beheerder\n(Dorien - Parameter & User Admin)"))
    Gast(("Student / Gast\n(Enkel Leesrechten)"))

    %% Ons Systeem
    System["HWT Centraal Data & Metadata Platform\n(React SPA + C# .NET 10 REST API)\nBeheer van werk- en finale versies, template-import,\nmetadata-registratie, audit trail & gecombineerde CSV-export"]

    %% Externe Systemen
    Excel_Files["Standaard Labo Excel-Templates\n(P_1, P_2 Fysico-Chemie & Biologie, DV_1)"]
    SharePoint["MS SharePoint / Teams\n(Opslag ruwe bestanden DV_2 & Online Sensoren)"]
    AnalyseTools["Lokale Analyse Tools\n(R, Python Jupyter, QGis)"]
    CKAN["HOGENT CKAN Catalogus\n(cads.hogent.be/metadata of Docker Dummy)"]

    %% Relaties
    Onderzoeker -- "Laadt templates in, registreert metadata,\ncorrigeert fouten & filtert datasets" --> System
    Beheerder -- "Definieert nieuwe meetparameters,\neenheden, rollen & gastcodes" --> System
    Gast -- "Bekijkt en doorzoekt vrijgegeven\nprojecten en metadata" --> System

    Excel_Files -- "Wordt ingeladen via\nTemplate Import (.xlsx / .csv)" --> System
    System -. "Verwijst via directe URL-link naar\nruwe project- en sensorbestanden" .-> SharePoint
    System -- "Genereert gefilterde & gecombineerde\nCSV/Excel-exports voor" --> AnalyseTools
    System -- "Pusht finale datasets & metadata\nvia CKAN REST API (POST)" --> CKAN
```

## 3. Level 2: Container Diagram (C4)

De mobiele PWA-opslag (`IndexedDB`) is verwijderd. We bouwen een schone Single Page Application in **React**, een **C# .NET 10 Web API**, een **PostgreSQL** database en een koppeling naar een (lokale Docker of centrale HOGENT) **CKAN-instantie**.

```mermaid
flowchart TD
    %% Actoren
    User(("HWT Onderzoeker / Beheerder\n(Desktop Browser - Kantoor of Thuis)"))

    subgraph "HWT Platform Infrastructuur (Docker / Cloud Hosting)"
        direction TB

        SPA["React Frontend (SPA)\n[TypeScript / JavaScript, Tailwind]\nSchermen voor Project/Metadata-overzicht,\nTemplate Upload, Data Explorer met 6 filters,\nInline Waarde-correctie & Parameterbeheer."]

        API["C# .NET 10 Web API\n[ASP.NET Core 10, EF Core, REST]\nVerwerkt Excel/CSV-templates, genereert\ngecombineerde exports, logt audit-wijzigingen\nen communiceert met CKAN API."]

        Auth["Authenticatie & Autorisatie\n[HOGENT SSO / OIDC of JWT Identity]\nRolgebaseerde toegang: Beheerder,\nOnderzoeker, Student/Gast."]

        Postgres[("Centrale Database\n[PostgreSQL]\nRelationele 3NF-opslag van projectmetadata,\nlocaties, dataset-versies, parameters,\nmetingen en audit-logs.")]
    end

    %% Externe Containers
    CKAN_Container["CKAN Instantie (Extern of Docker Dummy)\n[CKAN 2.9 REST API]\nCentrale HOGENT metadata-catalogus\n& repository voor finale datasets."]
    SharePoint_Ext["SharePoint / Teams\n[Externe Cloud Opslag]\nBevat originele Excel-bronnen & sensordata."]

    %% Relaties
    User -- "Gebruikt applicatie via HTTPS" --> SPA
    SPA -- "Authenticeert gebruiker" --> Auth
    SPA -- "REST API Calls (JSON / Multipart File Upload)" --> API
    API -- "Valideert token & rol" --> Auth
    API -- "Leest & schrijft via EF Core (SQL)" --> Postgres
    API -- "Pusht finale metadata & CSV\n(HTTPS POST /api/3/action/...)" --> CKAN_Container
    SPA -. "Opent externe bronlink" .-> SharePoint_Ext
```

## 4. Level 3: Backend Codeorganisatie (.NET 10) & Herzien 3NF Datamodel (ERD)

### 4.1 Backend Architectuur (`Controllers` & `Services`)

De overbodige validatie- en MMIF-rekenservices zijn geschrapt en vervangen door services die exact aansluiten op de workflow van Dorien en Cornelis:

* **`Controllers/` (Presentation Layer):**

  * `ProjectsController`: CRUD voor projecten, metadata en SharePoint-links (`DV_2`, sensoren).

  * `DatasetsController`: Uploaden van de 3 standaard Excel-templates (`P_1`, `P_2`, `DV_1`) en wisselen van status (`WERKVERSIE` <-> `FINAAL`).

  * `MeasurementsController`: Ophalen, filteren (op project, locatie, tijdstip, jaar, parameter, versie) en achteraf corrigeren van een individuele meetwaarde.

  * `ParametersController`: Scherm voor Dorien (Beheerder) om nieuwe parameters en basiseenheden toe te voegen.

  * `ExportAndCkanController`: Genereren van de gecombineerde CSV-export voor R/Python én pushen naar CKAN.

* **`Services/` (Business Logic Layer):**

  * `TemplateImportService`: Parset het tabblad `Measurements` (fysico-chemie), het tabblad `Data` (biologische tellingen + finale MMIF) en het tabblad `Metadata` (voor waterzuivering).

  * `CombinedCsvExportService`: Voegt fysico-chemische waarden en biologische MMIF-scores samen op basis van de 6 verplichte filters tot een direct in R/Python inleesbare CSV.

  * `AuditTrailService`: Legt bij elke achteraf gecorrigeerde meetwaarde vast wie deze heeft aangepast, wanneer, en wat de oude en nieuwe waarde was (eis *5.2*).

  * `CkanIntegrationService`: Zet een `FINAAL` gemarkeerde dataset om naar een CKAN-package en pusht deze naar de CKAN v2.9 API.

### 4.2 Herzien Entity Relationship Diagram (ERD - 3e Normaalvorm)

Wat is er aangepast t.o.v. versie 1?

1. **`ORGANISATIE` is verwijderd:** De tool is zuiver voor intern gebruik binnen HWT.

2. **`PROJECT` bevat nu rijke Metadata & SharePoint/CKAN-referenties:** Ondersteunt zowel volledig geïmporteerde projecten (`P_1`, `P_2`) als metadata-only projecten (`DV_2`, online sensoren).

3. **`DATASET_VERSIE` toegevoegd:** Maakt het mogelijk om meerdere versies van een bestand bij te houden, onderscheid te maken tussen `WERKVERSIE` en `FINAAL`, en altijd de link naar de originele bestandsnaam te bewaren (eis *1.3, 4.2* + mail *Cornelis*).

4. **`PARAMETER` en `STAALNAME` zijn opgeschoond:** Geen overbodige `min/max_meetbereik`, `replica_nummer` of `tax/ept/nst/swd/mts`-kolommen meer. Wel ondersteuning voor de finale `mmif_score` en onderscheid tussen `HOGENT` en `CITIZEN_SCIENCE` (eis *8.2, 8.3*).

5. **`WIJZIGING_LOG` (Audit Trail) toegevoegd:** Logt elke achteraf gecorrigeerde waarde (eis *2.5, 2.8, 5.2*).

```mermaid
erDiagram
    GEBRUIKER ||--o{ PROJECT : "beheert / maakt aan"
    GEBRUIKER ||--o{ DATASET_VERSIE : "importeert"
    GEBRUIKER ||--o{ WIJZIGING_LOG : "voert correctie uit"

    PROJECT ||--o{ DATASET_VERSIE : "bevat uploads / versies"

    LOCATIE ||--o{ STAALNAME : "heeft afnames op"
    DATASET_VERSIE ||--o{ STAALNAME : "bundelt metingen uit bestand"

    STAALNAME ||--o{ METING : "bevat finale resultaten"
    PARAMETER ||--o{ METING : "wordt gemeten als"
    METING ||--o{ WIJZIGING_LOG : "heeft wijzigingshistoriek"

    GEBRUIKER {
        int id PK
        string hogent_id UK "Voor HOGENT SSO koppeling"
        string identityserver_id UK "Voor HOGENT SSO koppeling"
        string naam
        string email UK
        string rol "Beheerder, Onderzoeker, Student_Gast"
        datetime aangemaakt_op
    }

    PROJECT {
        int id PK
        int aangemaakt_door_id FK
        string project_code UK "bv. P_1, P_2, DV_1, DV_2"
        string titel "bv. Monitoring Oppervlaktewater Roeselare"
        string type_analyse "Oppervlaktewater_P, Waterkwaliteit_DV, Waterzuivering_Sensor"
        string beschrijving_metadata "Vrije metadata, gebruikte sensoren, methodiek"
        string sharepoint_url "Directe link naar bronmap/bestand op Teams/SharePoint"
        string ckan_package_id "ID in HOGENT CKAN na publicatie (optioneel)"
        boolean is_historisch "True voor geïmporteerde historische reeksen"
    }

    DATASET_VERSIE {
        int id PK
        int project_id FK
        int geupload_door_id FK
        int versie_nummer "bv. 1, 2, 3"
        string status "WERKVERSIE of FINAAL"
        string template_type "Fysico_Chemie, Biologie_MMIF, Waterkwaliteit, Enkel_Metadata"
        string bron_bestand_naam "bv. P_1_2026_07_15_Resultaten...xlsx"
        string bestand_pad_of_url "Pad of link naar het originele bestand"
        datetime geupload_op
    }

    LOCATIE {
        int id PK
        string code "bv. OOST1, COL8, COL9 (niet aanpassen naar BAB!)"
        string waterloop_naam "bv. Babillebeek, Vijver, Openputwater"
        string watertype "bv. Bk, P, Vijver"
        float gps_lat "Optioneel voor QGis export"
        float gps_lon "Optioneel voor QGis export"
    }

    STAALNAME {
        int id PK
        int locatie_id FK
        int dataset_versie_id FK
        datetime datum_tijdstip "Meetmoment / Jaar (voor filtering)"
        string filter_status "Gefilterd, Niet_Gefilterd, NVT"
        string meet_instantie "HOGENT of CITIZEN_SCIENCE (voor biologie)"
        float finale_mmif_score "Optioneel: reeds in Excel berekende MMIF (bv. 0.25 of score/10)"
        string opmerkingen "Metadata op staalniveau"
    }

    PARAMETER {
        int id PK
        string code UK "bv. NO3_N, CL, PH, TAX_GAMMARIDAE"
        string naam "bv. Nitraat NO3-N, Chloride, Vlokreeft (Latijn/NL)"
        string standaard_eenheid "bv. mg/l, uS/cm, aantal (uit template)"
        string categorie "Fysico_Chemie, Biologie_Taxon, Microbiologie"
        boolean is_actief "Beheerd door Dorien via de UI"
    }

    METING {
        int id PK
        int staalname_id FK
        int parameter_id FK
        float waarde "Finale waarde (bv. gemiddelde uit tabblad Measurements of telling uit Data)"
        string eenheid_in_bestand "Meestal gelijk aan standaard_eenheid"
        string ruwe_tekst_waarde "Voor waarden zoals <0.08 of BDL indien nodig voor R/Python"
        boolean is_achteraf_gecorrigeerd "True indien aangepast na initiële import"
    }

    WIJZIGING_LOG {
        int id PK
        int meting_id FK
        int gewijzigd_door_id FK
        float oude_waarde
        float nieuwe_waarde
        string reden "bv. Typfout in originele labo-Excel gecorrigeerd na R-analyse"
        datetime gewijzigd_op
    }
```

## 5. Level 4: Sequentiediagrammen (Nieuwe Kern-Workflows)

### 5.1 Scenario A: Template Import (`P_1`/`P_2`) & Achteraf Corrigeren van een Foutieve Waarde

Dit diagram vervangt het oude offline veldwerk-diagram en toont de echte workflow van HWT: een template inladen op kantoor en nadien (na controle in R/Python) een foutieve waarde corrigeren met automatische audit-logging.

```mermaid
sequenceDiagram
    actor Onderzoeker as HWT Onderzoeker
    participant SPA as React SPA
    participant API as C# .NET 10 API
    participant DB as PostgreSQL

    Note over Onderzoeker,DB: STAP 1: Excel-Template Importeren op Kantoor
    Onderzoeker->>SPA: Uploadt 'P_1_2026_07_15_Resultaten...xlsx' (Status: WERKVERSIE)
    SPA->>API: POST /api/v1/datasets/import (Multipart file + projectId)
    API->>API: Lees tabblad 'Measurements' (enkel gemiddelden, behoud COL8/COL9)
    API->>DB: INSERT DATASET_VERSIE (v1, WERKVERSIE), STAALNAME & METING
    DB-->>API: Commit OK
    API-->>SPA: HTTP 201 Created (Overzicht geïmporteerde rijen)

    Note over Onderzoeker,DB: STAP 2: Fout ontdekt tijdens data-analyse -> Achteraf corrigeren
    Onderzoeker->>SPA: Opent Data Explorer, klikt 'Bewerk' bij meting #402 (oude waarde: 2950)
    Onderzoeker->>SPA: Voert nieuwe waarde '295' in + reden 'Kommafout in labo-sheet'
    SPA->>API: PATCH /api/v1/measurements/402 (nieuweWaarde: 295, reden: "...")
    API->>DB: UPDATE METING SET waarde = 295, is_achteraf_gecorrigeerd = true
    API->>DB: INSERT INTO WIJZIGING_LOG (meting_id, gebruiker_id, 2950, 295, timestamp)
    DB-->>API: Commit OK
    API-->>SPA: HTTP 200 OK (Meting bijgewerkt + Audit badge zichtbaar)
```

### 5.2 Scenario B: Gecombineerde CSV-Export (voor R/Python) & Publicatie naar CKAN

Dit diagram toont hoe onderzoekers fysico-chemische en biologische data combineren tot één CSV en hoe een finale versie naar de HOGENT CKAN-omgeving wordt gepusht.

```mermaid
sequenceDiagram
    actor Onderzoeker as HWT Onderzoeker
    participant SPA as React SPA
    participant API as C# .NET 10 API
    participant DB as PostgreSQL
    participant CKAN as HOGENT CKAN API

    Onderzoeker->>SPA: Filtert op Project='P_2', Jaar='2026', Versie='FINAAL'
    Onderzoeker->>SPA: Klikt op 'Download Combined CSV (voor R/Python)'
    SPA->>API: GET /api/v1/export/combined-csv?project=P_2&year=2026&status=FINAAL
    API->>DB: SELECT fysico-chemie metingen + biologische MMIF-scores
    DB-->>API: Gecombineerde ResultSet
    API->>API: Formatteer naar uniforme CSV (zoals P_2_monitoring_combined)
    API-->>SPA: HTTP 200 OK (File Stream: P_2_2026_Combined.csv)
    SPA-->>Onderzoeker: Downloadt CSV (direct klaar voor R / Jupyter / QGis)

    opt Dataset is afgerond en klaar voor Open Science / HOGENT Catalogus
        Onderzoeker->>SPA: Klikt op 'Push Finale Dataset naar CKAN'
        SPA->>API: POST /api/v1/projects/P_2/publish-ckan
        API->>CKAN: POST /api/3/action/package_create (Project Metadata JSON)
        CKAN-->>API: 200 OK (ckan_package_id)
        API->>CKAN: POST /api/3/action/resource_create (Upload Combined CSV)
        CKAN-->>API: 200 OK (Resource gepubliceerd)
        API->>DB: UPDATE PROJECT SET ckan_package_id = '...'
        API-->>SPA: Melding: "Succesvol gepubliceerd op cads.hogent.be/metadata!"
    end
```