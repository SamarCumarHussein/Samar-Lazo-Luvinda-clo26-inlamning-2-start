# Peer review-logg

> Den här filen ligger i **gruppens** repo och uppdateras under hela testningen och granskningen.
> Allt som krånglar ska in här, även det som verkar litet: glitchar, quirks, buggar, verktygsproblem och allt som tog tid att lösa.
> Den som hittar något skriver in det. Den som fixar det skriver in hur det lösts. Ingen fix är klar förrän den står här.

---

## Granskning

| Fält | Värde |
|------|-------|
| Granskad grupp (ni) | Sportstatistik (konsol) |
| Granskare (grupp, personer) | Marcus Medina |
| Datum för granskningen | 2026-12-05 |
| Granskaren har bjudits in som medarbetare (ja/nej) | ja |
| Granskningen klar och godkänd av den granskade gruppen (ja/nej, datum) | |

**Regel:** en annan grupp måste granska det slutliga resultatet. Två grupper får inte granska varandra.

---

## Ärenden

Ett ärende per problem. Ett nytt ärende för varje nytt problem. Numrera i ordning: `P1`, `P2`, `P3` och så vidare.

| ID | Datum | Typ | Vem hittade | Vad hände (steg för steg) | Förväntat | Status | Hur löstes det |
|----|-------|-----|-------------|---------------------------|-----------|--------|----------------|
| P1 | 2026-12-05 | bugg | Marcus (granskare) | Tom SQL Server i Docker, satte `DB_CONNECTION`, körde `dotnet run`. Programmet kraschar direkt vid start. | Databasen skapas och seedas | Löst | Konfigurerade båda relationerna mellan Match och Team med DeleteBehavior.NoAction i SportstatistikContext. Testade med en helt ny SQL Server i Docker och en tom databas. Databasen skapades utan fel och exempeldatan lades in.|
| P2 | 2026-12-05 | quirk | Marcus (granskare) | Startade utan `DB_CONNECTION`, och en gång när databasen inte gick att nå. Man får en lång röd stack trace. | Ett kort meddelande på svenska | Löst| Vi lade till en kontroll av `DB_CONNECTION` och en `try-catch` i `Program.cs` för att fånga upp fel som kan uppstå vid |
| P3 | 2026-12-05 | quirk | Marcus (granskare) | Registrera match, valde lag 1 mot lag 1, fyllde i mål, datum och anteckning. Först då kom "Ett lag kan inte möta sig självt." | Felet direkt efter att man valt bortalaget | Löst |Lade till en kontroll i MatchMenu efter valet av bortalag. |
| P4 | 2026-12-05 | quirk | Marcus (granskare) | Positioner, Ta bort position, valde "Övrigt". Fick frågan "Fortsätta? (j/n)", svarade j, och fick sedan veta att den inte får tas bort. | Säga nej direkt, innan frågan | Löst | Lade till en kontroll i PositionMenu som stoppar borttagning av Övrigt före bekräftelsen.|
| P5 | 2026-12-05 | quirk | Marcus (granskare) | Ta bort position, valde "Målvakt". Meddelandet blev "Något gick fel: En standardposition kan inte tas bort." | Samma sorts varning som för "Övrigt" | Löst | Lade till en kontroll med IsDefault i PositionMenu.|
| P6 | 2026-12-05 | quirk | Marcus (granskare) | Ta bort match. Utskriften blev "Match uppdaterad: Match borttagen: 1". | En rad som går att läsa direkt |Löst |Vi ändrade utskriften till en enkel och tydlig rad utan onödig text. |
| P7 | 2026-12-05 | quirk | Marcus (granskare) | Läste i `SquadLimitService`: vilka varningar som visats sparas bara i minnet. Efter omstart kommer samma 80 %-varning igen. | Varningen visas inte igen förrän säsongen byts (önskemål 4) | Löst | Vi lade till `Warned80` och `Warned100` i `SquadLimit` och ändrade `SquadLimitService` samt `SqlServerLeagueRepository` så att varningarna sparas i databasen per lag och säsong. |
| P8 | 2026-12-05 | quirk | Marcus (granskare) | Läste i `SportstatikSeed.cs`: matchdatumen räknas bakåt från dagens datum. Startar man programmet första gången i början av januari hamnar alla matcher på förra året, och tabellen för året blir tom. | Exempeldata som syns i tabellen | Löst | Vi lade till metoden `MatchDate` i `SportstatistikSeed.cs` som säkerställer att exempelmatchernas datum inte hamnar före den 1 januari innevarande år.|

**Typer:**
- **Glitch:** något som bara händer ibland.
- **Quirk:** något som fungerar men oväntat, eller som inte borde vara så.
- **Bugg:** något som är fel enligt kraven.
- **Krångel:** verktyg, installation, inloggning, Git, databas, miljö. Även sådant som inte är kodens fel men tog tid.

---

## Detaljer per ärende

Kopiera blocket nedan för varje ärende. Fyll i så mycket som ni kan. Ett kort svar är bättre än ingen logg.

### P1: databasen skapas inte mot en tom SQL Server

- **Typ:** bugg
- **Hittad av:** Marcus (granskare)
- **Datum:** 2026-12-05
- **Steg för att återskapa:**
  1. Starta en helt ny SQL Server i Docker (2022-latest), utan någon databas.
  2. `dotnet user-secrets set "DB_CONNECTION" "<connectionstring>" --project Sportstatistik-Konsol`
  3. `dotnet run --project Sportstatistik-Konsol`
- **Förväntat:** databasen och tabellerna skapas och exempeldata läggs in.
- **Faktiskt:** kraschar på `context.Database.EnsureCreated()` (`Program.cs` rad 33). Startar man en gång till kraschar det likadant.
- **Fel-meddelande (om något):** `Introducing FOREIGN KEY constraint 'FK_Matches_Teams_HomeTeamId' on table 'Matches' may cause cycles or multiple cascade paths. Specify ON DELETE NO ACTION or ON UPDATE NO ACTION, or modify other FOREIGN KEY constraints.`
- **Orsak (om ni vet den):** jag tror att det beror på att `Match` har två kopplingar till `Team` (hemmalag och bortalag, `SportstatistikContext.cs` rad 17–27). SQL Server vill inte att båda tar bort matcher automatiskt när ett lag tas bort. Hos er fanns nog databasen redan från en tidigare körning. Då gör `EnsureCreated()` ingenting, och felet syns inte.
  Jag testade att lägga till `.OnDelete(DeleteBehavior.Restrict)` på båda relationerna i en lokal kopia. Då skapades databasen, och allt annat jag testade fungerade (se nedan). Ni bestämmer förstås själva hur ni vill lösa det.
- **Tips för att testa själva:** byt namn på databasen i er connectionstring (till exempel `Database=SportTest1`). Då får ni en helt tom databas, precis som läraren.
- **Åtgärd:** Vi använde förslag ovan och konfigurerade båda relationerna med .OnDelete(DeleteBehavior.NoAction) i SportstatistikContext.cs.
- **Verifierad av:** (Samar). Testade med en helt ny SQL Server i Docker och en tom databas. Databasen skapades, exempeldata lades in och matcherna fanns kvar efter omstart av programmet.
- **Status:** Löst


### **P2: Programmet visar ett långt felmeddelande när databasen inte kan nås**

- **Typ:** bugg
- **Hittad av:** Marcus (granskare)
- **Datum:** 2026-12-06
- **Steg för att återskapa:**
  1. Ta bort `DB_CONNECTION` från User Secrets eller stäng av SQL Server i Docker.
  2. Kör `dotnet run --project Sportstatistik-Konsol`.
- **Förväntat:** Ett kort och tydligt felmeddelande på svenska som förklarar problemet.
- **Faktiskt:** Programmet visar ett långt felmeddelande med en röd stack trace.
- **Fel-meddelande (om något):** Felmeddelande om att anslutningen till databasen saknas eller inte fungerar.
- **Orsak (om ni vet den):** Felhanteringen fångade inte upp problemet på ett användarvänligt sätt.
- **Åtgärd:** Vi lade till en kontroll av `DB_CONNECTION` och en `try-catch` i `Program.cs` för att fånga upp fel som kan uppstå vid databasanslutningen. Användaren får nu ett kort felmeddelande på svenska i stället för en lång stack trace.
- **Verifierad av:** (Samar) Kontrollerade att programmet visar ett tydligt felmeddelande när `DB_CONNECTION` saknas eller när SQL Server inte är igång.
- **Status:** Löst


### **P3: Programmet upptäckte för sent om samma lag valdes som hemma- och bortalag**

- **Typ:** Bugg
- **Hittad av:** Marcus (granskare)
- **Datum:** 2026-12-06
- **Steg för att återskapa:**
  1. Välj att registrera en ny match.
  2. Välj samma lag som både hemma- och bortalag.
  3. Fyll i mål, datum och matchanteckning.
- **Förväntat:** Programmet visar direkt ett felmeddelande när samma lag väljs som hemma- och bortalag.
- **Faktiskt:** Programmet väntar tills all matchinformation har fyllts i innan felet visas.
- **Orsak:** Kontroll av att hemma- och bortalaget är olika saknades tidigt i registreringen.
- **Åtgärd:** Vi lade till en kontroll i `MatchMenu` direkt efter att bortalaget valts. Om båda lagen har samma ID visas ett felmeddelande och registreringen avbryts.
- **Verifierad av:** Samar. Testade att välja samma lag som hemma- och bortalag. Programmet visade felmeddelandet direkt.
- **Status:** Löst


### **P4: Programmet frågade om bekräftelse innan det stoppade borttagning av Övrigt**

- **Typ:** Bugg
- **Hittad av:** Marcus (granskare)
- **Datum:** 2026-12-06
- **Steg för att återskapa:**
  1. Öppna menyn för positioner.
  2. Välj att ta bort en position.
  3. Välj positionen Övrigt.
- **Förväntat:** Programmet visar direkt ett felmeddelande om att Övrigt inte får tas bort.
- **Faktiskt:** Programmet frågar först om användaren vill fortsätta. Först efter bekräftelsen visas felmeddelandet.
- **Orsak:** Kontroll av om positionen var Övrigt gjordes efter bekräftelsefrågan.
- **Åtgärd:** Vi flyttade kontrollen i `PositionMenu` så att programmet kontrollerar om positionen heter Övrigt innan det frågar om bekräftelse. Om det är Övrigt avbryts borttagningen direkt.
- **Verifierad av:** Samar. Testade att välja Övrigt. Programmet visade felmeddelandet direkt utan att fråga om bekräftelse.
- **Status:** Löst


### **P5: Programmet frågade om bekräftelse innan det stoppade borttagning av standardpositioner**

- **Typ:** Bugg
- **Hittad av:** Marcus (granskare)
- **Datum:** 2026-12-06
- **Steg för att återskapa:**
  1. Öppna menyn för positioner.
  2. Välj att ta bort en position.
  3. Välj en standardposition, till exempel Målvakt.
- **Förväntat:** Programmet visar direkt ett felmeddelande om att standardpositioner inte får tas bort.
- **Faktiskt:** Programmet frågar först om användaren vill fortsätta. Därefter visas ett generellt felmeddelande.
- **Orsak:** Kontroll av om positionen var en standardposition gjordes efter bekräftelsefrågan.
- **Åtgärd:** Vi lade till en kontroll av `IsDefault` i `PositionMenu` innan programmet frågar om bekräftelse. Om positionen är en standardposition avbryts borttagningen direkt.
- **Verifierad av:** Samar. Testade att välja Målvakt. Programmet visade felmeddelandet direkt utan att fråga om bekräftelse.
- **Status:** Löst

 
### **P6: Otydlig utskrift vid borttagning av match**

- **Typ:** quirk
- **Hittad av:** Marcus (granskare)
- **Datum:** 2026-12-05
- **Steg för att återskapa:** Välj alternativ 7 i huvudmenyn och ta bort en match.
- **Förväntat:** En rad som går att läsa direkt.
- **Faktiskt:** Utskriften blev "Match uppdaterad: Match borttagen: 1".
- **Fel-meddelande (om något):** Inget.
- **Orsak (om ni vet den):** MatchChangeLogger lade till texten "Match uppdaterad" framför meddelandet.
- **Tips för att testa själva:** Ta bort en match och kontrollera utskriften.
- **Åtgärd:** Vi ändrade utskriften till en enkel och tydlig rad utan onödig text.
- **Verifierad av:** Lazo 
- **Status:** Löst


### **P7: Truppgränsvarningar upprepades efter omstart av programmet**

- **Typ:** Quirk
- **Hittad av:** Marcus (granskare)
- **Datum:** 2026-12-05
- **Steg för att återskapa:**
  1. Sätt en truppgräns för ett lag.
  2. Lägg till spelare tills 80 %-varningen visas.
  3. Starta om programmet.
  4. Lägg till ytterligare en spelare utan att nå 100 %.
- **Förväntat:** Samma varning ska inte visas igen förrän säsongen byts enligt önskemål 4.
- **Faktiskt:** Samma 80 %-varning visades igen efter omstart.
- **Orsak:** Varningarna sparades i HashSet i `SquadLimitService` och försvann när programmet avslutades.
- **Åtgärd:** Vi lade till `Warned80` och `Warned100` i `SquadLimit` och ändrade `SquadLimitService` samt `SqlServerLeagueRepository` så att varningarna sparas i databasen per lag och säsong.
- **Verifierad av:** Lazo
- **Status:** Löst


### **P8: Exempelmatcher kunde hamna i föregående säsong**

- **Typ:** Quirk
- **Hittad av:** Marcus (granskare)
- **Datum:** 2026-12-05
- **Steg för att återskapa:**
  1. Starta programmet med en tom databas i början av januari.
  2. Visa serietabellen för innevarande år.
- **Förväntat:** Exempeldata ska synas i årets serietabell.
- **Faktiskt:** Exempelmatcherna kunde hamna på föregående år och årets tabell blev tom.
- **Orsak:** Matchdatumen räknades bakåt från dagens datum utan kontroll av årsskiftet.
- **Åtgärd:** Vi lade till metoden `MatchDate` i `SportstatistikSeed.cs` som säkerställer att exempelmatchernas datum inte hamnar före den 1 januari innevarande år.
- **Verifierad av:** Lazo. Bygget lyckades och serietabellen för 2026 visade alla fyra lag. Test med tom databas i början av januari återstår.
- **Status:** Åtgärdad, fullständig verifiering återstår.




### Det här testade jag med lösningen från P1, och det fungerade

- Lista lag, och tabellen för 2026 (sorteringen och `+2` och `2–1` ser rätt ut).
- Lägga till en egen position ("Libero"). En dubblett med liten bokstav ("libero") stoppas.
- Ta bort en egen position. Spelaren med den positionen flyttades till "Övrigt".
- Sätta truppgräns 3 för ett lag, och lägga till spelare. Varningen "har överskridit truppgränsen (4/3)" kom en gång och inte igen för nästa spelare.
- Ta bort en match med bekräftelse. Tabellen räknades om.
- Starta om programmet: datan fanns kvar, och exempeldatan lades inte in en gång till.

---

## Sammanfattning

- Antal ärenden totalt: 8
- Antal lösta: 8
- Antal accepterade (kvar, med motivering): 0
- Vad tog längst tid, och vad skulle ni göra annorlunda nästa gång:
 
