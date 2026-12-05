# Granskningsnotis (F4)

**Grupp:** Samar, Lazo, Luvinda  
**Datum:** 2026-12-05  


## Varför har ni inte ändrat det än?

`Sportstatistik-Konsol/Services/SquadLimitService.cs` i klassen `SquadLimitService`:

private readonly HashSet<(int TeamId, int Season)> _warned80 = new();

## Vad är svagt?

Det bryter mot SRP och persistens (datalagring). Vi sparar vilka lag som redan har fått 80 %-varningen i ett HashSet i minnet i stället för i databasen. Det betyder att om man stänger ner programmet och startar om det så glöms varningen bort och visas igen under samma säsong.

## Vad skulle behöva ändras?

1.Lägga till bool Warned80 och bool Warned100 i Models/SquadLimit.cs.

2.Göra en ny EF Core-migrering så att kolumnerna hamnar i databasen.

3.Uppdatera SqlServerLeagueRepository.cs så att flaggorna sparas när SaveSquadLimit körs.

4.Ta bort _warned80 och _warned100 från SquadLimitService.cs och läsa/uppdatera databasen i stället.

## Varför har ni inte ändrat det än?

Vi ville inte ändra i databastabellerna och skapa nya migreringar i slutet av projektet, eftersom det fanns risk att det skulle krocka med gruppens lokala databaser och andra merges. Lösningen i minnet fungerar så länge programmet är igång, så vi prioriterade att få alla andra funktioner klara i tid.
