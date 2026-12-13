/*******************************************************************
* Name: Addison Smith
* Date: 12/13/2026
* Assignment: SDC320 Course Project - Final Submission (Phase 3)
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
