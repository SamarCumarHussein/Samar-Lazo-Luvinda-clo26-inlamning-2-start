using Sportstatistik.Models;

namespace Sportstatistik.Services;

public class PositionService : IPositionService
{
    private readonly ILeagueRepository _repository;
    private const string ProtectedPositionName = "Övrigt";

    private static readonly string[] DefaultPositions =
    [
        "Målvakt",
        "Back",
        "Mittfält",
        "Forward",
        "Övrigt"
    ];

    public PositionService(ILeagueRepository repository)
    {
        _repository = repository;
        EnsureDefaultPositionsExist();
    }

    public List<Position> GetAll()
    {
        EnsureDefaultPositionsExist();
        return _repository.GetAllPositions();
    }

    public void Add(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Positionens namn får inte vara tomt.");
        }

        string trimmedName = name.Trim();

        bool alreadyExists = _repository.GetAllPositions()
            .Any(p => p.Name.Equals(trimmedName, StringComparison.OrdinalIgnoreCase));

        if (alreadyExists)
        {
            throw new ArgumentException($"Positionen \"{trimmedName}\" finns redan.");
        }

        _repository.AddPosition(new Position
        {
            Name = trimmedName,
            IsDefault = false
        });
    }

    public void Delete(int positionId)
    {
        Position? position = _repository.GetPosition(positionId);
        if (position == null)
        {
            throw new ArgumentException("Positionen hittades inte.");
        }

        if (position.Name.Equals(ProtectedPositionName, StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException($"Positionen \"{ProtectedPositionName}\" får aldrig tas bort.");
        }

        EnsureDefaultPositionsExist();
        _repository.DeletePositionAndReassignPlayers(positionId, ProtectedPositionName);
    }

    private void EnsureDefaultPositionsExist()
    {
        List<Position> existing = _repository.GetAllPositions();

        foreach (string defaultName in DefaultPositions)
        {
            bool exists = existing.Any(p => p.Name.Equals(defaultName, StringComparison.OrdinalIgnoreCase));
            if (!exists)
            {
                _repository.AddPosition(new Position
                {
                    Name = defaultName,
                    IsDefault = true
                });
            }
        }
    }
}