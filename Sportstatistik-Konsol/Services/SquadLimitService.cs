
using Sportstatistik.Models;

namespace Sportstatistik.Services;

public class SquadLimitService : ISquadLimitService
{
    private readonly ILeagueRepository _repository;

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

        SquadLimit? existing = _repository.GetSquadLimits(season)
            .FirstOrDefault(s => s.TeamId == teamId);

        if (existing != null)
        {
            existing.MaxPlayers = maxPlayers;
            _repository.SaveSquadLimit(existing);
        }
        else
        {
            _repository.SaveSquadLimit(new SquadLimit
            {
                TeamId = teamId,
                Season = season,
                MaxPlayers = maxPlayers,
                Warned80 = false,
                Warned100 = false
            });
        }
    }

    public List<string> CheckSquadLimit(int teamId, int season)
    {
        List<string> warnings = new();

        SquadLimit? limit = _repository.GetSquadLimits(season)
            .FirstOrDefault(s => s.TeamId == teamId);

        if (limit == null || limit.MaxPlayers < 1)
        {
            return warnings;
        }

        Team? team = _repository.GetTeam(teamId);
        string teamName = team?.Name ?? $"Lag {teamId}";

        int playerCount = _repository.GetPlayers(teamId).Count;
        double ratio = (double)playerCount / limit.MaxPlayers;

        string? message = null;
        bool changed = false;

        if (ratio >= 1.0)
        {
            if (!limit.Warned100)
            {
                message = playerCount > limit.MaxPlayers
                    ? $"{teamName} har överskridit truppgränsen ({playerCount}/{limit.MaxPlayers} spelare)."
                    : $"{teamName} har nått 100 % av truppgränsen ({playerCount}/{limit.MaxPlayers} spelare).";

                limit.Warned100 = true;
                changed = true;
            }

            if (!limit.Warned80)
            {
                limit.Warned80 = true;
                changed = true;
            }
        }
        else if (ratio >= 0.8 && !limit.Warned80)
        {
            message = $"{teamName} har nått minst 80 % av truppgränsen ({playerCount}/{limit.MaxPlayers} spelare).";

            limit.Warned80 = true;
            changed = true;
        }

        if (changed)
        {
            _repository.SaveSquadLimit(limit);
        }

        if (message != null)
        {
            warnings.Add(message);
            LimitThresholdReached?.Invoke(message);
        }

        return warnings;
    }
}
