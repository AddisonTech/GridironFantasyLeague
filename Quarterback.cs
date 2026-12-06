/*******************************************************************
* Name: Addison Smith
* Date: 12/6/2026
* Assignment: SDC320 Course Project - Database Implementation (Phase 2)
*
* Represents a quarterback.
* Inherits from Player and overrides CalculatePoints with the
* QB scoring rules. Scoring weights are private constants.
*/
public class Quarterback : Player
{
    private const double YardsPerPassPoint = 25.0;
    private const double PassTdPoints = 4;
    private const double InterceptionPoints = -2;
    private const double YardsPerRushPoint = 10.0;
    private const double RushTdPoints = 6;
    private const double FumblePoints = -2;

    public Quarterback(int id, string name, string nflTeam, int? teamId)
        : base(id, name, nflTeam, teamId)
    {
    }

    public override string Position
    {
        get { return "QB"; }
    }

    public override string[] RelevantStats
    {
        get
        {
            return new string[] { "PassYards", "PassTDs", "Interceptions", "RushYards", "RushTDs", "FumblesLost" };
        }
    }

    public override double CalculatePoints(WeeklyStat stat)
    {
        return stat.PassYards / YardsPerPassPoint
            + stat.PassTDs * PassTdPoints
            + stat.Interceptions * InterceptionPoints
            + stat.RushYards / YardsPerRushPoint
            + stat.RushTDs * RushTdPoints
            + stat.FumblesLost * FumblePoints;
    }
}
