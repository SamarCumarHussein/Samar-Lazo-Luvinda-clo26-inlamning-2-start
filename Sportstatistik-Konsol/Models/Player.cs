namespace Sportstatistik.Models;

/// <summary>
/// En spelare, som hör till ett lag.
/// </summary>
public class Player
{
    public int Id { get; set; }
    public int TeamId { get; set; }
    public string Position { get; set; } = "";
    public string FirstName { get; set; } = "";
}
