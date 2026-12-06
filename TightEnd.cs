/*******************************************************************
* Name: Addison Smith
* Date: 12/6/2026
* Assignment: SDC320 Course Project - Database Implementation (Phase 2)
*
* Represents a tight end (1.5 points per reception, tight end premium).
* Inherits from Player and overrides CalculatePoints with the
* TE scoring rules. Scoring weights are private constants.
*/
public class TightEnd : Player
{
    private const double YardsPerPoint = 10.0;
    private const double TdPoints = 6;
    private const double ReceptionPoints = 1.5;
    private const double FumblePoints = -2;

    public TightEnd(int id, string name, string nflTeam, int? teamId)
        : base(id, name, nflTeam, teamId)
    {
    }

    public override string Position
    {
        get { return "TE"; }
    }

    public override string[] RelevantStats
    {
        get
        {
            return new string[] { "Receptions", "RecYards", "RecTDs", "FumblesLost" };
        }
    }

    public override double CalculatePoints(WeeklyStat stat)
    {
        return stat.Receptions * ReceptionPoints
            + stat.RecYards / YardsPerPoint
            + stat.RecTDs * TdPoints
            + stat.FumblesLost * FumblePoints;
    }
}
