
using Microsoft.EntityFrameworkCore;
using Sportstatistik.Data;
using Sportstatistik.Models;

namespace Sportstatistik.Services;

public class SqlServerLeagueRepository : ILeagueRepository
{
    private readonly SportstatistikContext _context;

    public SqlServerLeagueRepository(SportstatistikContext context)
    {
        _context = context;
    }

    // Hämtar alla lag från databasen.
    public List<Team> GetAllTeams()
    {
        return _context.Teams.ToList();
    }

    // Hämtar ett lag med ett visst id.
    public Team? GetTeam(int id)
    {
        return _context.Teams.FirstOrDefault(t => t.Id == id);
    }

    // Sparar ett nytt lag.
    public void AddTeam(Team team)
    {
        _context.Teams.Add(team);
        _context.SaveChanges();
    }

    // Hämtar alla spelare som tillhör ett visst lag.
    public List<Player> GetPlayers(int teamId)
    {
        return _context.Players
            .Where(p => p.TeamId == teamId)
            .ToList();
    }

    // Sparar en ny spelare.
    public void AddPlayer(Player player)
    {
        _context.Players.Add(player);
        _context.SaveChanges();
    }

    // Hämtar alla matcher.
    public List<Match> GetAllMatches()
    {
        return _context.Matches
            .Include(m => m.HomeTeam)
            .Include(m => m.AwayTeam)
            .ToList();
    }

    // Hämtar en match med ett visst id.
    public Match? GetMatch(int id)
    {
        return _context.Matches
            .Include(m => m.HomeTeam)
            .Include(m => m.AwayTeam)
            .FirstOrDefault(m => m.Id == id);
    }

    // Sparar en ny match.
    public void AddMatch(Match match)
    {
        if (match.HomeTeamId == match.AwayTeamId)
        {
            throw new ArgumentException("Ett lag kan inte möta sig självt.");
        }

        _context.Matches.Add(match);
        _context.SaveChanges();
    }

    // Tar bort en match med ett visst id.
    public void DeleteMatch(int id)
    {
        Match? match = _context.Matches.Find(id);

        if (match != null)
        {
            _context.Matches.Remove(match);
            _context.SaveChanges();
        }
    }

    // Hämtar alla positioner.
    public List<Position> GetAllPositions()
    {
        return _context.Positions.ToList();
    }

    // Hämtar en position med ett visst id.
    public Position? GetPosition(int id)
    {
        return _context.Positions.FirstOrDefault(p => p.Id == id);
    }

    // Sparar en ny position.
    public void AddPosition(Position position)
    {
        _context.Positions.Add(position);
        _context.SaveChanges();
    }

    // Tar bort en position och flyttar spelare med den positionen till "Övrigt".
    public void DeletePositionAndReassignPlayers(int positionId, string fallbackPositionName)
    {
        Position? position = _context.Positions.Find(positionId);

        if (position == null)
        {
            return;
        }

        if (position.IsDefault)
        {
            throw new InvalidOperationException(
                "En standardposition kan inte tas bort.");
        }

        List<Player> affectedPlayers = _context.Players
            .Where(p => p.Position == position.Name)
            .ToList();

        foreach (Player player in affectedPlayers)
        {
            player.Position = fallbackPositionName;
        }

        _context.Positions.Remove(position);
        _context.SaveChanges();
    }

    // Hämtar alla truppgränser för en säsong.
    public List<SquadLimit> GetSquadLimits(int season)
    {
        return _context.SquadLimits
            .Where(s => s.Season == season)
            .ToList();
    }

    // Skapar eller uppdaterar en truppgräns för ett lag och en säsong.
    public void SaveSquadLimit(SquadLimit limit)
    {
        SquadLimit? existing = _context.SquadLimits
            .FirstOrDefault(s => s.TeamId == limit.TeamId && s.Season == limit.Season);

        if (existing != null)
        {
            existing.MaxPlayers = limit.MaxPlayers;
            existing.Warned80 = limit.Warned80;
            existing.Warned100 = limit.Warned100;
        }
        else
        {
            _context.SquadLimits.Add(limit);
        }

        _context.SaveChanges();
    }
}
