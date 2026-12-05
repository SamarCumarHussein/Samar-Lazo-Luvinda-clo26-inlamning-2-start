using Microsoft.EntityFrameworkCore;
using Sportstatistik.Services;

namespace Sportstatistik.Data;
public class RepositoryFactory : IRepositoryFactory
{
    public (ILeagueRepository Repository, SportstatistikContext Context)
        Create(string connectionString)
    { 
        // Skapar inställningarna som behövs för att ansluta till SQL Server med EF Core.
        var options = new DbContextOptionsBuilder<SportstatistikContext>()
            .UseSqlServer(connectionString)
            .Options;

        // Skapar databaskontexten som används för att kommunicera med databasen.
        SportstatistikContext context =
            new SportstatistikContext(options);

        // Repository som hanterar projektens database operation
        ILeagueRepository repository =
            new SqlServerLeagueRepository(context);

        // Returnerar både repositoryt och databaskontexten så att Program.cs kan använda dem.
        return (repository, context);
    }
}