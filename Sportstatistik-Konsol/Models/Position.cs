namespace Sportstatistik.Models;

/// <summary>
/// En spelarposition, till exempel "Målvakt" eller "Forward".
/// </summary>
public class Position
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public bool IsDefault { get; set; } 


    // Beställningen kräver att användaren kan lägga till egna positioner,
    // och att "Övrigt" aldrig kan tas bort (önskemål 3).
}
