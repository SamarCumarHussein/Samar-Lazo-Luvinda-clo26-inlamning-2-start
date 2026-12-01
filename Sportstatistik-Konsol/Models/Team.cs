namespace Sportstatistik.Models;

/// <summary>
/// Ett lag i korpserien. Minimal modell: bara det som README:n kräver.
/// </summary>
public class Team
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public List<Player> Players { get; set; } = new(); 
    
}
