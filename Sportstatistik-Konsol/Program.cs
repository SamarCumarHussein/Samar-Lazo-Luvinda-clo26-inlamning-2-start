// Startpunkt för Sportstatistik (konsol).
using System.Globalization;
using System.Text;
using Sportstatistik.Data;
using Microsoft.Extensions.Configuration;
using Sportstatistik.Services;
using Sportstatistik.UI;

// Svenska tecken och svenskt format på tal och datum.
Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("sv-SE");
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("sv-SE");

// Connection string läses från User Secrets.
var config = new ConfigurationBuilder()
    .AddUserSecrets<Program>()
    .Build();

string? connectionString = config["DB_CONNECTION"];

// Kontrollerar att connection string finns innan programmet försöker ansluta till databasen.
if (string.IsNullOrWhiteSpace(connectionString))
{
    Console.WriteLine("Fel: Databasanslutningen saknas. Kontrollera DB_CONNECTION i User Secrets.");
    return;
}
//Fångar upp fel som kan uppstå vid anslutning till databasen
try
{
    // Factory skapar databaskontexten och repositoryt.
    IRepositoryFactory factory = new RepositoryFactory();

    var (repository, context) = factory.Create(connectionString);

    // Skapar databasen och lägger in exempeldata.
    context.Database.EnsureCreated();
    SportstatistikSeed.Seed(context);

    // Skapar tjänster.
    IStandingsService standings = new StandingsService(repository);
    IPositionService positions = new PositionService(repository);
    ISquadLimitService squadLimits = new SquadLimitService(repository);
    IResultFormatter formatter = new ResultFormatter();

    // Skapar menyer och Observer.
    var teamMenu = new TeamMenu(repository, positions, squadLimits);
    var notifier = new MatchChangeNotifier();
    var logger = new MatchChangeLogger(notifier);

    var matchMenu = new MatchMenu(repository, formatter, notifier);
    var standingsMenu = new StandingsMenu(standings, formatter);
    var positionMenu = new PositionMenu(positions);
    var squadLimitMenu = new SquadLimitMenu(squadLimits, repository);

    Console.WriteLine("Välkommen till Sportstatistik!");

    new Menu("Sportstatistik", exitLabel: "Avsluta")
        .Add("1", "Lista lag", teamMenu.ListTeams)
        .Add("2", "Lägg till lag", teamMenu.AddTeam)
        .Add("3", "Registrera match", matchMenu.RegisterMatch)
        .Add("4", "Visa tabell", standingsMenu.ShowStandings)
        .Add("5", "Lägg till spelare i ett lag", teamMenu.AddPlayer)
        .Add("6", "Lista matcher", matchMenu.ListMatches)
        .Add("7", "Ta bort match", matchMenu.DeleteMatch)
        .Add("8", "Lista spelare i ett lag", teamMenu.ListPlayers)
        .Add("9", "Positioner", positionMenu.Run)
        .Add("10", "Truppgränser", squadLimitMenu.Run)
        .Run();

    Console.WriteLine("Hej då!");
}
catch (Exception ex)
{
    // Den skickar meddelar om att anslutningen till databasen misslyckades.
    Console.WriteLine("Fel: Det går inte att ansluta till databasen. Kontrollera att SQL Server är igång .");
    Console.WriteLine($"Tekniskt fel: {ex.Message}");
}