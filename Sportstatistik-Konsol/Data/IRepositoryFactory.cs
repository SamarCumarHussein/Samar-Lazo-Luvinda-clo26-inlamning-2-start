using Sportstatistik.Services;

namespace Sportstatistik.Data;

public interface IRepositoryFactory
{
    (ILeagueRepository Repository, SportstatistikContext Context)
        Create(string connectionString);
}
