# Inlämning 2: Grupparbete

> Projektnamn: Sportstatistik

---

## Upplägg

- **Gränssnitt:** Konsol
- **Databas:** SQL Server
- **App:** Ett konsolbaserat system för att hantera en fotbollsliga med lag, spelare, matcher, serietabeller, spelarpositioner och truppgränser.

## Projektstruktur

| Mapp/fil   | Beskrivning                                 |
|------------|-------------------------------------------- |
| Data       | Databaskontext och seedning av exempeldata  |
| Models     | Klasser som beskriver projektets data       |
| Services   | Affärslogik, beräkningar och tjänster       |
| UI         | Konsolmenyer och användargränssnitt         |
| Program.cs | Startar programmet och kopplar ihop delarna |

## Så kör du projektet
Projektet kräver .NET 10 SDK och Docker Desktop för att köra SQL Server.
Annars går det inte!


## UML-klassdiagram
```mermaid
classDiagram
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

Minst tre förbättringar i er egen kod, före och efter:

### 1. Rensning av Player-modellen
- Problem: Modellen innehöll onödiga egenskaper.
- Före: LastName, BirthDate, HairColor, HeightCm och Religion.
- Efter: Vi tog bort egenskaper som inte behövdes.
- Varför blev det bättre? Modellen blev enklare och tydligare.

### 2. Flytt av skapandet av repository

- **Problem:** `Program.cs` ansvarade för att skapa databaskontexten och repositoryt.
- **Före:** All kod för att skapa dem låg direkt i `Program.cs`.
- **Efter:** Vi skapade `IRepositoryFactory` och `RepositoryFactory` för att samla skapandet på ett ställe.
- **Varför blev det bättre?** `Program.cs` blev tydligare och ansvaret bättre uppdelat.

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
|Factory	|IRepositoryFactory och RepositoryFactory|	Samla skapandet av databaskontexten och repositoryt på ett ställe|

### Mönster vi valt bort

Vi valde att inte lägga till fler designmönster än Repository, Factory och Observer. Vi bedömde att dessa mönster räckte för projektets behov. Fler mönster hade kunnat göra lösningen mer komplicerad utan att tillföra någon tydlig nytta.

## Granskning

- Granskningsnotis: [GRANSKNINGSNOTIS.md](GRANSKNINGSNOTIS.md)


## AI-deklaration

| Verktyg | Vad användes det till | Vilka filer / delar | Vad ändrades efter granskning |


## Tekniker

- C# / .NET 10
- SQL Server
- Entity Framework Core
- Docker
- Git och GitHub 
- Rider 
- VS