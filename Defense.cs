/*******************************************************************
* Name: Addison Smith
* Date: 12/6/2026
* Assignment: SDC320 Course Project - Database Implementation (Phase 2)
*
* Represents an NFL team defense and special teams unit.
* Inherits from Player and overrides CalculatePoints with the
* DEF scoring rules. Scoring weights are private constants.
*/
public class Defense : Player
{
    private const double SackPoints = 1;
    private const double TurnoverPoints = 2;
    private const double TdPoints = 6;

    public Defense(int id, string name, string nflTeam, int? teamId)
        : base(id, name, nflTeam, teamId)
    {
    }

    public override string Position
    {
        get { return "DEF"; }
    }

    public override string[] RelevantStats
    {
        get
        {
            return new string[] { "Sacks", "DefInterceptions", "FumbleRecoveries", "DefTDs", "PointsAllowed" };
        }
    }

    public override double CalculatePoints(WeeklyStat stat)
    {
        return stat.Sacks * SackPoints
            + stat.DefInterceptions * TurnoverPoints
            + stat.FumbleRecoveries * TurnoverPoints
            + stat.DefTDs * TdPoints
            + PointsAllowedScore(stat.PointsAllowed);
    }

    //Points-allowed tier; private because only this class uses it
    private double PointsAllowedScore(int allowed)
    {
        if (allowed == 0) return 10;
        if (allowed <= 6) return 7;
        if (allowed <= 13) return 4;
        if (allowed <= 20) return 1;
        if (allowed <= 27) return 0;
        if (allowed <= 34) return -1;
        return -4;
    }
}
