/*******************************************************************
* Name: Addison Smith
* Date: 12/6/2026
* Assignment: SDC320 Course Project - Database Implementation (Phase 2)
*
* Interface for anything in the league that earns fantasy points.
* Player and FantasyTeam both implement it, so reports can rank a
* single player or a whole team with the same code.
*/
public interface IScorable
{
    //Returns the fantasy points earned in the given week
    double GetTotalPoints(int week);

    //Returns a formatted description of how the points were earned
    string GetScoreSummary(int week);
}
