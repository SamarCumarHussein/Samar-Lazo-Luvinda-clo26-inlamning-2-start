namespace Sportstatistik.Models;

/// <summary>
/// Ett lag i korpserien. Minimal modell: bara det som README:n kräver.
/// </summary>
public class Team
{
    public int Id { get; set; }
    public string Name { get; set; } = "";

    // Används för kopplingen mellan laget och dess spelare i databasen.
    public List<Player> Players { get; set; } = new(); 
    
}
