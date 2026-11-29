/*******************************************************************
* Name: Addison Smith
* Date: 11/29/2026
* Assignment: SDC320 Course Project - Class Implementation (Phase 1)
*
* Main application class. Creates the League, offers to load the
* sample league, and starts the menu.
*
* Phase 1 keeps all data in memory. Phase 2 (Week 4) adds the
* LeagueDatabase class so teams, players, stats and matchups are saved
* to SQLite between runs.
*/
public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine();
        Console.WriteLine("Addison Smith - Gridiron Fantasy League Manager");
        Console.WriteLine("SDC320 Course Project, Phase 1: Class Implementation");
        Console.WriteLine();

        League league = new League("Gridiron Fantasy League");

        Console.Write("Load the sample league? (Y/N): ");
        string? answer = Console.ReadLine();
        if (answer != null && answer.Trim().ToUpper().StartsWith("Y"))
        {
            SampleData.Load(league);
            Console.WriteLine("Sample league loaded: 4 teams, 26 players, stats for weeks 1 and 2.");
        }
        Console.WriteLine();

        LeagueMenu menu = new LeagueMenu(league);
        menu.Run();
    }
}
