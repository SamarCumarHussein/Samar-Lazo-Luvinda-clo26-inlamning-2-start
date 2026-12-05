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
```mermaid-diagrams

classDiagram
    direction TB

    class Team {
        +int Id
        +string Name
        +List~Player~ Players
    }

    class Match {
        +int Id
        +int HomeTeamId
        +int AwayTeamId
        +int HomeGoals
        +int AwayGoals
        +DateTime MatchDate
        +string Note
    }

    class Player {
        +int Id
        +int TeamId
        +string Position
        +string FirstName
    }

    class Position {
        +int Id
        +string Name
        +bool IsDefault
    }

    class SquadLimit {
        +int TeamId
        +int Season
        +int MaxPlayers
    }

    class StandingRow {
        +int TeamId
        +string TeamName
        +int Played
        +int Won
        +int Drawn
        +int Lost
        +int GoalsFor
        +int GoalsAgainst
        +int GoalDifference
        +int Points
    }

    Team "1" --> "0..*" Player : består av
    Player "0..*" --> "1" Position : tilldelas

    Team "1" --> "0..*" Match : spelar hemma
    Team "1" --> "0..*" Match : spelar borta

    Team "1" --> "0..*" SquadLimit : begränsas av
    Team "1" --> "0..*" StandingRow : har tabellstatistik


```
## Refactoring-logg

Här redovisas minst tre förbättringar som har gjorts i projektets kod.

### 1.

- **Problem:** 
- **Före:** .
- **Efter:** 
- **Varför blev det bättre?** 

### 2. 

- **Problem:** 
- **Före:** 
- **Efter:** 
- **Varför blev det bättre?**

### 3. Separering av matchnotifieringar

- **Problem:** Information om matchändringar behöver kunna skickas till andra delar av programmet.
- **Före:** 
- **Efter:** `MatchChangeNotifier` skickar händelser och `MatchChangeLogger` lyssnar på dem.
- **Varför blev det bättre?** Klasserna får tydligare ansvarsområden och blir mindre beroende av varandra.

## Fält och data

| Entitet | Fält | Behålls / tas bort | Motivering |
|---|---|---|---|
| Team | Id | Behålls | Identifierar laget |
| Team | Name | Behålls | Lagrar lagets namn, som visas i tabellen och i matchlistan |
| Team | Players | Behålls | Kopplar laget till dess spelare, så att vi kan räkna spelare mot truppgränsen |
| Player | Id | Behålls | Identifierar spelaren |
| Player | TeamId | Behålls | Kopplar spelaren till ett lag |
| Player | FirstName | Behålls | Lagrar spelarens förnamn, som visas i spelarlistan |
| Player | Position | Behålls | Lagrar spelarens position som positionens namn. Vid borttagning av en position flyttas spelarna till "Övrigt" |
| Player | LastName | Tas bort | Programmet visar bara förnamn, så efternamn behövs inte |
| Player | BirthDate | Tas bort | Ålder används inte i någon funktion |
| Player | HairColor | Tas bort | Används inte av programmet |
| Player | HeightCm | Tas bort | Används inte av programmet |
| Player | Religion | Tas bort | Används inte av programmet, och är en känslig personuppgift som vi inte ska spara i onödan |
| Match | Id | Behålls | Identifierar matchen |
| Match | HomeTeamId | Behålls | Identifierar hemmalaget |
| Match | HomeTeam | Behålls | Referens till hemmalaget, så att lagnamnet kan hämtas utan extra sökning |
| Match | AwayTeamId | Behålls | Identifierar bortalaget |
| Match | AwayTeam | Behålls | Referens till bortalaget, så att lagnamnet kan hämtas utan extra sökning |
| Match | HomeGoals | Behålls | Lagrar hemmalagets mål, som behövs för resultat och tabell |
| Match | AwayGoals | Behålls | Lagrar bortalagets mål, som behövs för resultat och tabell |
| Match | MatchDate | Behålls | Anger matchdatum, och året avgör vilken säsong matchen hör till |
| Match | Note | Behålls | Möjliggör en valfri kommentar till matchen |
| Position | Id | Behålls | Identifierar positionen |
| Position | Name | Behålls | Lagrar positionens namn |
| Position | IsDefault | Behålls | Skiljer standardpositionerna från användarens egna, så att standardpositioner inte kan tas bort |
| SquadLimit | TeamId | Behålls | Identifierar laget, och är en del av primärnyckeln |
| SquadLimit | Season | Behålls | Anger säsongen, och är en del av primärnyckeln |
| SquadLimit | MaxPlayers | Behålls | Anger lagets maximala antal spelare och används för varningarna vid 80 % och 100 % |

## Designmönster

| Mönster | Var i koden | Varför |
|---|---|---|
| Repository | ILeagueRepository och SqlServerLeagueRepository | Separera databasåtkomst från övrig programlogik |
| Observer | MatchChangeNotifier och MatchChangeLogger | Meddela när en match ändras genom händelser |

### Mönster vi valt bort

Vi har inte lagt till fler designmönster eftersom Repository och Observer täcker de behov vi har i projektet.

## Granskning

Granskning och testning:



## AI-deklaration

| Verktyg | Vad användes det till | Vilka filer / delar | Vad ändrades efter granskning |

## Git och samarbete

Projektet har utvecklats gemensamt med Git och GitHub. 
Ändringar har sparats genom commits och pushats till gruppens repository.

Vi tre, Lazo, Samar och Luvinda har valt att använda en gemensam kanban för att organisera arbetsuppgifter och följa projektets utveckling.