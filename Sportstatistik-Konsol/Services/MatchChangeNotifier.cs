namespace Sportstatistik.Services;

public class MatchChangeNotifier
{
    public event Action<string>? MatchChanged;

    public void Notify(string message)
    {
        MatchChanged?.Invoke(message);
    }
}