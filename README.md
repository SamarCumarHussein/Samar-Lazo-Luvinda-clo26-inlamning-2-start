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


## Gränssnittsplanen
HUVUDMENY
|
|-- Hantera lag
|   |-- Visa lag
|   |-- Lägg till lag
|   |-- Ta bort lag
|
|-- Hantera spelare
|   |-- Visa spelare
|   |-- Lägg till spelare
|   |-- Ta bort spelare
|
|-- Hantera matcher
|   |-- Visa matcher
|   |-- Registrera match
|   |-- Ta bort match
|
|-- Serietabell
|   |-- Visa aktuell tabell
|
|-- Hantera positioner
|   |-- Visa positioner
|   |-- Lägg till position
|   |-- Ta bort position
|
|-- Avsluta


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
- **Problem:** Modellen innehöll onödiga egenskaper.
- **Före:** LastName, BirthDate, HairColor, HeightCm och Religion.
public class Player
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateTime BirthDate { get; set; }
    public string HairColor { get; set; }
    public int HeightCm { get; set; }
    public string Religion { get; set; }
}
- **Efter:** Vi tog bort egenskaper som inte behövdes.
public class Player
{
    public int Id { get; set; }
    public int TeamId { get; set; }
    public string Position { get; set; } = "";

    public string FirstName { get; set; } = "";
}
- **Varför** blev det bättre? Modellen blev enklare och tydligare.

### 2. Flytt av skapandet av repository

- **Problem:** I början av projektet användes exempeldata som sparades i minnet och försvann när programmet stängdes.
- **Före:**  Lag, spelare och matcher skapades i InMemoryLeagueRepository.
 private void Seed()
    {
        AddTeam(new Team { Name = "Ummis IF" });
        AddTeam(new Team { Name = "Bryggeriet BK" });
        AddTeam(new Team { Name = "Kontoret FF" });
        AddTeam(new Team { Name = "Lagret United" });

- **Efter:** Vi flyttade seed-datan till den separata klassen SportstatistikSeed.cs.
using Sportstatistik.Models;

namespace Sportstatistik.Data;

public class SportstatistikSeed
{
    public static void Seed(SportstatistikContext context)
    {
        if (context.Teams.Any())
        {
            return;
        }

        context.Teams.Add(new Team { Name = "Ummis IF" });
        context.Teams.Add(new Team { Name = "Bryggeriet BK" });
        context.Teams.Add(new Team { Name = "Kontoret FF" });
        context.Teams.Add(new Team { Name = "Lagret United" });

        context.SaveChanges();

- **Varför blev det bättre?** Program.cs blev kortare och mer lättläst. Seedningen fick ett eget ansvar och koden blev enklare att ha koll på.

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
|---------|-----------------------|---------------------|-------------------------------|
|Claude/OpenAI | Förklaringar av designmönstren Repository, Factory och Observer. Hjälp med att förstå felmeddelanden och felsöka SQL Server, Docker och databasanslutningen. Återkoppling på kodstruktur, UML-diagram och dokumentation. Även förslag på kod och förbättringar. | Data/SportstatistikContext.cs, Data/RepositoryFactory.cs, Data/IRepositoryFactory.cs, Services/SqlServerLeagueRepository.cs, Data/SportstatistikSeed.cs, UI/MatchMenu.cs, UI/PositionMenu.cs, Program.cs, README och GRUPP.md | Koden skrevs på egen hand med hjälp av förklaringarna och förslagen som stöd. Jag gick igenom koden, byggde projektet och testade funktionerna själv. Jag felsökte bland annat databasanslutningen, SQL Server, seedningen och relationerna mellan lag och matcher. Jag granskade även förslagen på kodförbättringar och bestämde själv vilka ändringar som passade projektet. Ändringarna gjordes och kontrollerades stegvis, och arbetet dokumenterades genom egna commits.|


## Tekniker

- C# / .NET 10
- SQL Server
- Entity Framework Core
- Docker
- Git och GitHub 
- Rider 
- VS