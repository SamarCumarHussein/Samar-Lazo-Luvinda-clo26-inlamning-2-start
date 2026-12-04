namespace Sportstatistik.Services;

public class MatchChangeLogger
{
    public MatchChangeLogger(MatchChangeNotifier notifier)
    {
        notifier.MatchChanged += OnMatchChanged;
    }

    private void OnMatchChanged(string message)
    {
        Console.WriteLine($"Match uppdaterad: {message}");
    }
}