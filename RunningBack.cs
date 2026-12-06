/*******************************************************************
* Name: Addison Smith
* Date: 12/6/2026
* Assignment: SDC320 Course Project - Database Implementation (Phase 2)
*
* Represents a running back (half point per reception).
* Inherits from Player and overrides CalculatePoints with the
* RB scoring rules. Scoring weights are private constants.
*/
public class RunningBack : Player
{
    private const double YardsPerPoint = 10.0;
    private const double TdPoints = 6;
    private const double ReceptionPoints = 0.5;
    private const double FumblePoints = -2;

    public RunningBack(int id, string name, string nflTeam, int? teamId)
        : base(id, name, nflTeam, teamId)
    {
    }

    public override string Position
    {
        get { return "RB"; }
    }

    public override string[] RelevantStats
    {
        get
        {
            return new string[] { "RushYards", "RushTDs", "Receptions", "RecYards", "RecTDs", "FumblesLost" };
        }
    }

    public override double CalculatePoints(WeeklyStat stat)
    {
        return stat.RushYards / YardsPerPoint
            + stat.RushTDs * TdPoints
            + stat.Receptions * ReceptionPoints
            + stat.RecYards / YardsPerPoint
            + stat.RecTDs * TdPoints
            + stat.FumblesLost * FumblePoints;
    }
}
