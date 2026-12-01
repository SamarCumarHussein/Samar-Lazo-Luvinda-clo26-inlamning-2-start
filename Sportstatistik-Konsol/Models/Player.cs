namespace Sportstatistik.Models;

/// <summary>
/// En spelare, som hör till ett lag.
/// Fälten kommer från beställarens gamla Excel-ark. Utvärdera vart och ett i README:ns
/// avsnitt "Fält och data", och ta bort de fält som programmet inte behöver.
/// </summary>
public class Player
{
    public int Id { get; set; }
    public int TeamId { get; set; }
    public string Position { get; set; } = "";

    public string FirstName { get; set; } = "";
}
