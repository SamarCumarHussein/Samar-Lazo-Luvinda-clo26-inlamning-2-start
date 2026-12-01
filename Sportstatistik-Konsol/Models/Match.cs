namespace Sportstatistik.Models;

/// <summary>
/// En spelad match. Minimal modell: bara det som README:n kräver.
/// </summary>
public class Match
{
    public int Id { get; set; }
    public int HomeTeamId { get; set; }
    public Team HomeTeam { get; set; } = null!;
    public int AwayTeamId { get; set; }
    public Team AwayTeam { get; set; } = null!;
    public int HomeGoals { get; set; }
    public int AwayGoals { get; set; }
    public DateTime MatchDate { get; set; }
    public string? Note { get; set; }

    // Beställningen kräver datum och en valfri anteckning. Datumet avgör vilken säsong matchen hör till (önskemål 2).
    // Fundera på om ni vill spara lagens namn här, eller slå upp dem via HomeTeamId och AwayTeamId.
    // När ni lägger till fälten: uppdatera även UI/MatchMenu.cs så att användaren kan fylla i dem.
}
