/*******************************************************************
* Name: Addison Smith
* Date: 12/6/2026
* Assignment: SDC320 Course Project - Database Implementation (Phase 2)
*
* Represents a wide receiver (full point per reception).
* Inherits from Player and overrides CalculatePoints with the
* WR scoring rules. Scoring weights are private constants.
*/
public class WideReceiver : Player
{
    private const double YardsPerPoint = 10.0;
    private const double TdPoints = 6;
    private const double ReceptionPoints = 1.0;
    private const double FumblePoints = -2;

    public WideReceiver(int id, string name, string nflTeam, int? teamId)
        : base(id, name, nflTeam, teamId)
    {
    }

    public override string Position
    {
        get { return "WR"; }
    }

    public override string[] RelevantStats
    {
        get
        {
            return new string[] { "Receptions", "RecYards", "RecTDs", "RushYards", "RushTDs", "FumblesLost" };
        }
    }

    public override double CalculatePoints(WeeklyStat stat)
    {
        return stat.Receptions * ReceptionPoints
            + stat.RecYards / YardsPerPoint
            + stat.RecTDs * TdPoints
            + stat.RushYards / YardsPerPoint
            + stat.RushTDs * TdPoints
            + stat.FumblesLost * FumblePoints;
    }
}
