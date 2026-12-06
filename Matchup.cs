/*******************************************************************
* Name: Addison Smith
* Date: 12/6/2026
* Assignment: SDC320 Course Project - Database Implementation (Phase 2)
*
* Represents one head-to-head game between two fantasy teams in a
* given week. Decide() pulls each team's weekly score through IScorable,
* stores the final scores, and records the result on both teams. The
* scores and Completed flag can only be set by Decide().
*/
public class Matchup
{
    public int MatchupId { get; set; }
    public int Week { get; private set; }
    public FantasyTeam HomeTeam { get; private set; }
    public FantasyTeam AwayTeam { get; private set; }
    public double HomeScore { get; private set; }
    public double AwayScore { get; private set; }
    public bool Completed { get; private set; }

    public Matchup(int week, FantasyTeam home, FantasyTeam away)
    {
        if (home == away)
        {
            throw new ArgumentException("A team cannot play itself");
        }
        Week = week;
        HomeTeam = home;
        AwayTeam = away;
    }

    //Loading constructor - rebuilds a matchup saved in the database. The
    //team records already include this result, so it is not recorded again.
    public Matchup(int id, int week, FantasyTeam home, FantasyTeam away,
        double homeScore, double awayScore, bool completed)
        : this(week, home, away)
    {
        MatchupId = id;
        HomeScore = homeScore;
        AwayScore = awayScore;
        Completed = completed;
    }

    //Scores both teams and records the result; does nothing if already played
    public void Decide()
    {
        if (Completed)
        {
            return;
        }

        HomeScore = HomeTeam.GetTotalPoints(Week);
        AwayScore = AwayTeam.GetTotalPoints(Week);

        if (HomeScore > AwayScore)
        {
            HomeTeam.RecordResult('W', HomeScore);
            AwayTeam.RecordResult('L', AwayScore);
        }
        else if (AwayScore > HomeScore)
        {
            HomeTeam.RecordResult('L', HomeScore);
            AwayTeam.RecordResult('W', AwayScore);
        }
        else
        {
            HomeTeam.RecordResult('T', HomeScore);
            AwayTeam.RecordResult('T', AwayScore);
        }

        Completed = true;
    }

    public override string ToString()
    {
        string result;
        if (!Completed)
        {
            result = "not played yet";
        }
        else if (HomeScore == AwayScore)
        {
            result = "tie";
        }
        else
        {
            result = "winner " + (HomeScore > AwayScore ? HomeTeam.TeamName : AwayTeam.TeamName);
        }

        return string.Format("Wk {0}: {1} {2:F2} vs {3} {4:F2}, {5}",
            Week, HomeTeam.TeamName, HomeScore, AwayTeam.TeamName, AwayScore, result);
    }
}
