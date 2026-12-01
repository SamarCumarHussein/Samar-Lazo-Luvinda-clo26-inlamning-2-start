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
}
