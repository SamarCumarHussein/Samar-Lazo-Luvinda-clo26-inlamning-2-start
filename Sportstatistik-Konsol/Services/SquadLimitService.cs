using Sportstatistik.Models;

namespace Sportstatistik.Services;

public class SquadLimitService : ISquadLimitService
{
    private readonly ILeagueRepository _repository;

    // Håller koll på vilka (TeamId, Season) som redan fått 80%- respektive 100%-varning (Önskemål 4).
    // Nyckeln innehåller Season, så vid säsongsbyte triggas varningen på nytt.
    private readonly HashSet<(int TeamId, int Season)> _warned80 = new();
    private readonly HashSet<(int TeamId, int Season)> _warned100 = new();

    // Observer-event som meddelar prenumeranter när en truppgräns nås.
    public event Action<string>? LimitThresholdReached;

    public SquadLimitService(ILeagueRepository repository)
    {
        _repository = repository;
    }

    public List<SquadLimit> GetLimits(int season)
    {
        return _repository.GetSquadLimits(season);
    }

    public void SetLimit(int teamId, int season, int maxPlayers)
    {
        if (maxPlayers < 1)
        {
            throw new ArgumentException("Truppgränsen måste vara minst 1 spelare.");
        }

        Team? team = _repository.GetTeam(teamId);
        if (team == null)
        {
            throw new ArgumentException("Laget hittades inte.");
        }

        _repository.SaveSquadLimit(new SquadLimit
        {
            TeamId = teamId,
            Season = season,
            MaxPlayers = maxPlayers
        });

        // Om gränsen ändras för säsongen nollställer vi varningshistoriken för laget den säsongen
        // så att nya trösklar kan utvärderas korrekt.
        _warned80.Remove((teamId, season));
        _warned100.Remove((teamId, season));
    }

    public List<string> CheckSquadLimit(int teamId, int season)
    {
        List<string> warnings = new();

        SquadLimit? limit = _repository.GetSquadLimits(season)
            .FirstOrDefault(s => s.TeamId == teamId);

        // Om ingen gräns är satt för laget under säsongen finns inget att varna om.
        if (limit == null || limit.MaxPlayers < 1)
        {
            return warnings;
        }

        Team? team = _repository.GetTeam(teamId);
        string teamName = team?.Name ?? $"Lag {teamId}";

        int playerCount = _repository.GetPlayers(teamId).Count;
        double ratio = (double)playerCount / limit.MaxPlayers;

        // Kontrollera 100 % först
        if (ratio >= 1.0)
        {
            if (_warned100.Add((teamId, season)))
            {
                string message = playerCount > limit.MaxPlayers
                    ? $"{teamName} har överskridit truppgränsen ({playerCount}/{limit.MaxPlayers} spelare)."
                    : $"{teamName} har nått 100 % av truppgränsen ({playerCount}/{limit.MaxPlayers} spelare).";

                warnings.Add(message);
                LimitThresholdReached?.Invoke(message);
            }

            // Markera även 80 % som hanterad om laget hoppade direkt från <80 % till 100 % (t.ex. vid maxPlayers = 1)
            _warned80.Add((teamId, season));
        }
        else if (ratio >= 0.8)
        {
            // Önskemål 4: Samma 80 %-varning visas inte igen förrän säsongen byts.
            if (_warned80.Add((teamId, season)))
            {
                string message = $"{teamName} har nått minst 80 % av truppgränsen ({playerCount}/{limit.MaxPlayers} spelare).";
                warnings.Add(message);
                LimitThresholdReached?.Invoke(message);
            }
        }

        return warnings;
    }
}