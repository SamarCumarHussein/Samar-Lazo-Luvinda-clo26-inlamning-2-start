using Sportstatistik.Models;

namespace Sportstatistik.Services;

public class StandingsService : IStandingsService
{
    private readonly ILeagueRepository _repository;

    public StandingsService(ILeagueRepository repository)
    {
        _repository = repository;
    }

    public List<StandingRow> GetStandings(int season)
    {
        List<Team> teams = _repository.GetAllTeams();
        Dictionary<int, StandingRow> rowsByTeamId = teams.ToDictionary(
            t => t.Id,
            t => new StandingRow
            {
                TeamId = t.Id,
                TeamName = t.Name
            });

        // Önskemål 2: Säsongen följer kalenderåret (1 jan – 31 dec) baserat på MatchDate.
        IEnumerable<Match> seasonMatches = _repository.GetAllMatches()
            .Where(m => m.MatchDate.Year == season);

        foreach (Match match in seasonMatches)
        {
            if (!rowsByTeamId.TryGetValue(match.HomeTeamId, out StandingRow? home))
            {
                home = new StandingRow
                {
                    TeamId = match.HomeTeamId,
                    TeamName = match.HomeTeam?.Name ?? $"Lag {match.HomeTeamId}"
                };
                rowsByTeamId[match.HomeTeamId] = home;
            }

            if (!rowsByTeamId.TryGetValue(match.AwayTeamId, out StandingRow? away))
            {
                away = new StandingRow
                {
                    TeamId = match.AwayTeamId,
                    TeamName = match.AwayTeam?.Name ?? $"Lag {match.AwayTeamId}"
                };
                rowsByTeamId[match.AwayTeamId] = away;
            }

            home.Played++;
            away.Played++;

            home.GoalsFor += match.HomeGoals;
            home.GoalsAgainst += match.AwayGoals;

            away.GoalsFor += match.AwayGoals;
            away.GoalsAgainst += match.HomeGoals;

            if (match.HomeGoals > match.AwayGoals)
            {
                home.Won++;
                home.Points += 3;
                away.Lost++;
            }
            else if (match.HomeGoals < match.AwayGoals)
            {
                away.Won++;
                away.Points += 3;
                home.Lost++;
            }
            else
            {
                home.Drawn++;
                away.Drawn++;
                home.Points += 1;
                away.Points += 1;
            }
        }

        foreach (StandingRow row in rowsByTeamId.Values)
        {
            row.GoalDifference = row.GoalsFor - row.GoalsAgainst;
        }

        // Funktion 7: Sortera på poäng, målskillnad, gjorda mål, sedan lagnamn.
        return rowsByTeamId.Values
            .OrderByDescending(r => r.Points)
            .ThenByDescending(r => r.GoalDifference)
            .ThenByDescending(r => r.GoalsFor)
            .ThenBy(r => r.TeamName, StringComparer.Create(new System.Globalization.CultureInfo("sv-SE"), ignoreCase: true))
            .ToList();
    }
}