namespace Sportstatistik.Services;

public class ResultFormatter : IResultFormatter
{
    public string FormatResult(int homeGoals, int awayGoals)
    {
        return $"{homeGoals}\u2013{awayGoals}";
    }

    public string FormatGoalDifference(int goalDifference)
    {
        return goalDifference switch
        {
            > 0 => $"+{goalDifference}",
            < 0 => goalDifference.ToString(),
            0 => "0"
        };
    }
}