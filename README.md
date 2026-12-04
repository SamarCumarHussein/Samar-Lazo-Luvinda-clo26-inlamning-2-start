# Sportstatistik – Konsol

## Om projektet

Sportstatistik är ett konsolprogram för att hantera en korpserie. 
Programmet gör det möjligt att administrera lag, spelare, matcher och serietabeller.
Vi använder även designmönstret Observer för att kunna skicka notifieringar när en match uppdateras, exempelvis när en match registreras eller ändras.
### Funktioner

- Lista och lägga till lag.
- Registrera och lista matcher.
- Ta bort matcher.
- Visa serietabell för en säsong.
- Lägga till och lista spelare.
- Hantera spelarpositioner.
- Hantera truppgränser för lag och säsonger.

## Tekniker

- C#
- .NET 10
- SQL Server
- Entity Framework Core
- Docker
- Git och GitHub 
- Rider 
- VS

## Upplägg

- **Gränssnitt:** Konsol
- **Databas:** SQL Server
- **App:** Ett konsolprogram för att hantera en korpserie med lag, spelare, matcher, tabeller, positioner och truppgränser.

## Projektstruktur

| Mapp/fil | Beskrivning |
|---|---|
| Data | Databaskontext och seedning av exempeldata |
| Models | Klasser som beskriver projektets data |
| Services | Affärslogik, beräkningar och tjänster |
| UI | Konsolmenyer och användargränssnitt |
| Program.cs | Startar programmet och kopplar ihop delarna |

## Så kör du projektet

Projektet kräver .NET 10 SDK och Docker Desktop för att köra SQL Server.
Annars går det inte!

Klona projektet:

```bash
git clone https://github.com/SamarCumarHussein/Samar-Lazo-Luvinda-clo26-inlamning-2-start.git
```

Gå till projektmappen:

```bash
cd Sportstatistik-Konsol
```

Starta SQL Server med Docker:

```bash
docker run -d --name sqlserver -e ACCEPT_EULA=Y -e MSSQL_SA_PASSWORD=<ett-starkt-lösenord> -p 1433:1433 mcr.microsoft.com/mssql/server:2022-latest
```

Installera och konfigurera User Secrets:

```bash
dotnet user-secrets init
dotnet user-secrets set "DB_CONNECTION" "Server=localhost,1433;Database=Sportstatistik;User Id=sa;Password=<ert-lösenord>;TrustServerCertificate=True;"
```

Bygg och starta projektet:

```bash
dotnet restore
dotnet build
dotnet run
```

## Databas

Vi valde att använda SQL Server tillsammans med Entity Framework Core för att lagra information om lag, spelare, matcher, positioner och truppgränser.
Vi valde även SQL Server eftersom databasen hanterar relationerna mellan projektets olika entiteter.

## UML-klassdiagram

```mermaid
classDiagram
    class Team {
        int Id
        string Name
        List~Player~ Players
    }

    class Player {
        int Id
        int TeamId
        string Position
        string FirstName
    }

    class Match {
        int Id
        int HomeTeamId
        Team HomeTeam
        int AwayTeamId
        Team AwayTeam
        int HomeGoals
        int AwayGoals
        DateTime MatchDate
        string Note
    }

    class Position {
        int Id
        string Name
        bool IsDefault
    }

    class SquadLimit {
        int TeamId
        int Season
        int MaxPlayers
    }

    class ILeagueRepository {
        <<interface>>
    }

    class SqlServerLeagueRepository

    class IStandingsService {
        <<interface>>
        +GetStandings(int season)
    }

    class StandingsService {
        +GetStandings(int season)
    }

    class MatchChangeNotifier {
        +MatchChanged event
        +Notify(string message)
    }

    class MatchChangeLogger {
        +MatchChangeLogger(MatchChangeNotifier notifier)
    }

    Team "1" --> "*" Player : Players
    Team "1" --> "*" Match : HomeTeam
    Team "1" --> "*" Match : AwayTeam

    ILeagueRepository <|.. SqlServerLeagueRepository
    IStandingsService <|.. StandingsService

    StandingsService --> ILeagueRepository
    MatchChangeNotifier --> MatchChangeLogger : MatchChanged
```

Klassdiagrammet visar projektets olika klasser och hur de hänger ihp. 
Varje klass innehåller egenskaper som beskriver vilken information den lagrar.

`Id` fungerar som Primary Key (primärnyckel) och identifierar varje post unikt. 
Foreign Keys (främmande nycklar), till exempel `TeamId` i Player och `HomeTeamId` och `AwayTeamId` i Match, kopplar ihop poster i olika tabeller.

Relationerna visar exempelvis att ett lag kan ha flera spelare och matcher. 
Uppdelningen gör koden tydligare och lättare att underhålla.

## Refactoring-logg

Här redovisas minst tre förbättringar som har gjorts i projektets kod.

### 1. Separering av databasåtkomst

- **Problem:** Databasåtkomst och övrig logik behöver hållas åtskilda.
- **Före:** .
- **Efter:** Databasåtkomsten hanteras genom `ILeagueRepository` och `SqlServerLeagueRepository`.
- **Varför blev det bättre?** Det blir lättare att underhålla och ändra databasåtkomsten utan att påverka resten av programmet.

### 2. Separering av tabellberäkningar

- **Problem:** Beräkningar för serietabellen behöver hållas separerade från användargränssnittet.
- **Före:** 
- **Efter:** Beräkningarna hanteras av `StandingsService`.
- **Varför blev det bättre?** Logiken blir lättare att testa och återanvända.

### 3. Separering av matchnotifieringar

- **Problem:** Information om matchändringar behöver kunna skickas till andra delar av programmet.
- **Före:** 
- **Efter:** `MatchChangeNotifier` skickar händelser och `MatchChangeLogger` lyssnar på dem.
- **Varför blev det bättre?** Klasserna får tydligare ansvarsområden och blir mindre beroende av varandra.

## Fält och data

| Entitet | Fält | Behålls / tas bort | Motivering |
|---|---|---|---|
| Team | Id | Behålls | Identifierar laget |
| Team | Name | Behålls | Lagrar lagets namn |
| Team | Players | Behålls | Kopplar laget till dess spelare |
| Player | Id | Behålls | Identifierar spelaren |
| Player | TeamId | Behålls | Kopplar spelaren till ett lag |
| Player | FirstName | Behålls | Lagrar spelarens förnamn |
| Player | Position | Behålls | Lagrar spelarens position |
| Match | Id | Behålls | Identifierar matchen |
| Match | HomeTeamId | Behålls | Identifierar hemmalaget |
| Match | HomeTeam | Behålls | Referens till hemmalaget |
| Match | AwayTeamId | Behålls | Identifierar bortalaget |
| Match | AwayTeam | Behålls | Referens till bortalaget |
| Match | HomeGoals | Behålls | Lagrar hemmalagets mål |
| Match | AwayGoals | Behålls | Lagrar bortalagets mål |
| Match | MatchDate | Behålls | Anger matchdatum och säsong |
| Match | Note | Behålls | Möjliggör en valfri kommentar |
| Position | Id | Behålls | Identifierar positionen |
| Position | Name | Behålls | Lagrar positionens namn |
| Position | IsDefault | Behålls | Anger om positionen är en standardposition |
| SquadLimit | TeamId | Behålls | Identifierar laget |
| SquadLimit | Season | Behålls | Anger säsongen |
| SquadLimit | MaxPlayers | Behålls | Anger lagets maximala antal spelare |

## Designmönster

| Mönster | Var i koden | Varför |
|---|---|---|
| Repository | ILeagueRepository och SqlServerLeagueRepository | Separera databasåtkomst från övrig programlogik |
| Observer | MatchChangeNotifier och MatchChangeLogger | Meddela när en match ändras genom händelser |

### Mönster vi valt bort

Vi har inte lagt till fler designmönster eftersom Repository och Observer täcker de behov vi har i projektet.

## Granskning

Granskning och testning:

Vi har inte hittat någon grupp som kan göra en granskning.
Därför finns det inget att fylla i just nu.

## AI-deklaration

| Verktyg | Vad användes det till | Vilka filer / delar | Vad ändrades efter granskning |

## Git och samarbete

Projektet har utvecklats gemensamt med Git och GitHub. 
Ändringar har sparats genom commits och pushats till gruppens repository.

Vi tre, Lazo, Samar och Luvinda har valt att använda en gemensam kanban för att organisera arbetsuppgifter och följa projektets utveckling.