# Granskningsnotis (F4)

**Grupp:** Samar, Lazo, Luvinda  
**Datum:** 2026-12-05  


## Varför har ni inte ändrat det än?

`Sportstatistik-Konsol/Services/SquadLimitService.cs` i klassen `SquadLimitService`:

private readonly HashSet<(int TeamId, int Season)> _warned80 = new();

## Vad är svagt?

Det bryter mot SRP och persistens (datalagring). Vi sparar vilka lag som redan har fått 80 %-varningen i ett HashSet i minnet i stället för i databasen. Det betyder att om man stänger ner programmet och startar om det så glöms varningen bort och visas igen under samma säsong.

## Vad skulle behöva ändras?
Vi behöver ändra så att informationen om visade varningar sparas i SQL Server i stället för i minnet. Vi behöver lägga till Warned80 och Warned100 i SquadLimit.cs, uppdatera databasen och ändra SqlServerLeagueRepository.cs och SquadLimitService.cs så att varningarna sparas och hämtas från databasen

## Varför har ni inte ändrat det än?

Vi ska ändra lösningen så att både 80 %- och 100 %-varningarna sparas i SQL Server. På så sätt kommer programmet ihåg vilka varningar som redan har visats, även efter omstart. Detta behöver åtgärdas för att uppfylla önskemål 4.