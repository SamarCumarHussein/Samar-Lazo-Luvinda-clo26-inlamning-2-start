# Peer review

**Reviewed by:** Marcus Medina
**Approved by:** [fylls i när ni godkänt]
**Granskad grupp:** Sportstatistik (konsol)

Hej! Jag har klonat ert repo, byggt det och kört det mot en helt tom SQL Server i Docker, på samma sätt som läraren kommer att göra. Allt jag hittade står i `peer_review_log.md` (P1–P8), med steg för steg. Här är det viktigaste.

## Styrkor (tre, med exempel från koden)

1. **Tabellen blir rätt.** `StandingsService.GetStandings` räknar poäng, vinster och målskillnad, filtrerar på kalenderår och sorterar på poäng, målskillnad, gjorda mål och sist namn. Jag registrerade och tog bort matcher, och tabellen räknades om rätt varje gång. `ResultFormatter` visar `2–1` och `+2` precis som beställaren ville.
2. **Positionerna är genomtänkta.** `PositionService` stoppar dubbletter även med liten bokstav ("libero" när "Libero" finns), och när jag tog bort en egen position flyttades spelaren till "Övrigt". Smart att `EnsureDefaultPositionsExist` ser till att standardpositionerna alltid finns.
3. **Bra uppdelning, och snyggt bygge.** `dotnet build` ger 0 fel och 0 varningar. Menyerna pratar bara med `ILeagueRepository` och era services, och `RepositoryFactory` gör `Program.cs` kortare. Datan finns kvar efter omstart, och seeden lägger inte in exempeldatan två gånger. Tabellen "Fält och data" i README är tydlig, med en motivering för varje fält.

## Förbättringsförslag (tre, med konkret förslag)

1. **Databasen skapas inte på en ny dator (P1). Det här är det viktigaste!** Mot en tom SQL Server kraschar programmet på `EnsureCreated()` (`Program.cs` rad 33), på grund av de två kopplingarna från `Match` till `Team` (`SportstatistikContext.cs` rad 17–27). Det fungerar säkert hos er för att databasen redan fanns. Testa med ett nytt databasnamn i er connectionstring, så ser ni felet. Läs gärna P1 i loggen: där står hur jag fick det att fungera lokalt. Passa också på att fånga felet vid start (P2), så att man får ett kort meddelande i stället för en stack trace.
2. **Några dokument är inte klara än.** Jag såg att `peer_review_log.md` och `GRANSKNINGSNOTIS.md` var tomma, och att AI-deklarationen i README bara har rubrikraden. I README saknas också gränssnittsplanen (en skiss över menyerna) och en kort förklaring till UML-diagrammet (vad är en klass, vad är en relation). Refactoring-loggen ska ha kodutdrag före och efter, och i punkt 3 är "Före:" tomt. I `GRUPP.md` saknas gruppnamnet och länken till kanban. Git-namnen i "Vem gjorde vad" stämmer inte riktigt med namnen i `git log`.
3. **Små saker i koden.**
   - I `StandingsService.cs` rad 31–49 finns två nästan likadana block, ett för hemmalaget och ett för bortalaget. Kan de bli en hjälpmetod?
   - `SquadLimitService` har ett event, `LimitThresholdReached`, men ingen lyssnar på det. Ska det användas, eller kan det tas bort?
   - `MatchChangeLogger` skriver till `Console` fast den ligger i `Services/`.
   - Kommentarerna "Du behöver bygga ut detta mer" från startrepot ligger kvar (`MatchMenu.cs` rad 62, `ILeagueRepository.cs` rad 29).
   - I `.csproj` finns 48 rader `Content Remove` med en sökväg från en egen dator. De har nog kommit från IDE:n och kan tas bort.
   - P3–P8 i loggen är små quirks, till exempel att man skriver in hela matchen innan man får veta att ett lag inte kan möta sig självt.

## Beslut

- [ ] Godkänd
- [x] Ändring begärd (punktlista ovan)

Lycka till med sista biten, appen känns riktigt bra när den väl är igång! Säg till när P1 är fixad, så kör jag igen mot en tom databas.
