/*******************************************************************
* Name: Addison Smith
* Date: 12/6/2026
* Assignment: SDC320 Course Project - Database Implementation (Phase 2)
*
* Represents a kicker (field goals scored by distance).
* Inherits from Player and overrides CalculatePoints with the
* K scoring rules. Scoring weights are private constants.
*/
public class Kicker : Player
{
    private const double ShortFgPoints = 3;
    private const double MidFgPoints = 4;
    private const double LongFgPoints = 5;
    private const double MissedFgPoints = -1;
    private const double XpPoints = 1;

    public Kicker(int id, string name, string nflTeam, int? teamId)
        : base(id, name, nflTeam, teamId)
    {
    }

    public override string Position
    {
        get { return "K"; }
    }

    public override string[] RelevantStats
    {
        get
        {
            return new string[] { "Fg0To39", "Fg40To49", "Fg50Plus", "FgMissed", "XpMade" };
        }
    }

    public override double CalculatePoints(WeeklyStat stat)
    {
        return stat.Fg0To39 * ShortFgPoints
            + stat.Fg40To49 * MidFgPoints
            + stat.Fg50Plus * LongFgPoints
            + stat.FgMissed * MissedFgPoints
            + stat.XpMade * XpPoints;
    }
}
