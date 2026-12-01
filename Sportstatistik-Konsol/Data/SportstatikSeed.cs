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

        context.Players.Add(new Player { TeamId = 1, FirstName = "Alex", Position = "Målvakt" });
        context.Players.Add(new Player { TeamId = 1, FirstName = "Robin", Position = "Back" });
        context.Players.Add(new Player { TeamId = 1, FirstName = "Kim", Position = "Mittfält" });
        context.Players.Add(new Player { TeamId = 1, FirstName = "Sam", Position = "Forward" });

        context.Players.Add(new Player { TeamId = 2, FirstName = "Charlie", Position = "Målvakt" });
        context.Players.Add(new Player { TeamId = 2, FirstName = "Noa", Position = "Forward" });

        context.Players.Add(new Player { TeamId = 3, FirstName = "Love", Position = "Back" });
        context.Players.Add(new Player { TeamId = 3, FirstName = "Mika", Position = "Övrigt" });

        context.Players.Add(new Player { TeamId = 4, FirstName = "Ellis", Position = "Mittfält" });
        context.Players.Add(new Player { TeamId = 4, FirstName = "Juno", Position = "Back" });
        context.Players.Add(new Player { TeamId = 4, FirstName = "Tove", Position = "Forward" });
        context.Players.Add(new Player { TeamId = 4, FirstName = "Vide", Position = "Målvakt" });

        context.Matches.Add(new Match { HomeTeamId = 1, AwayTeamId = 2, HomeGoals = 2, AwayGoals = 1, MatchDate = DateTime.Today.AddDays(-30) });
        context.Matches.Add(new Match { HomeTeamId = 3, AwayTeamId = 4, HomeGoals = 0, AwayGoals = 0, MatchDate = DateTime.Today.AddDays(-25) });
        context.Matches.Add(new Match { HomeTeamId = 2, AwayTeamId = 3, HomeGoals = 3, AwayGoals = 1, MatchDate = DateTime.Today.AddDays(-20) });
        context.Matches.Add(new Match { HomeTeamId = 4, AwayTeamId = 1, HomeGoals = 1, AwayGoals = 2, MatchDate = DateTime.Today.AddDays(-15) });
        context.Matches.Add(new Match { HomeTeamId = 1, AwayTeamId = 3, HomeGoals = 1, AwayGoals = 1, MatchDate = DateTime.Today.AddDays(-10) });
        context.Matches.Add(new Match { HomeTeamId = 4, AwayTeamId = 2, HomeGoals = 2, AwayGoals = 2, MatchDate = DateTime.Today.AddDays(-5) });

        context.SaveChanges();
    }
}
