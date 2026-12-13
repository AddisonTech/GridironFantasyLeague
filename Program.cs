/*******************************************************************
* Name: Addison Smith
* Date: 12/13/2026
* Assignment: SDC320 Course Project - Final Submission (Phase 3)
*
* Main application class. Opens (or creates) the league.db SQLite
* database, loads the saved league from it, offers to load the sample
* league the first time when the database is empty, and starts the menu.
*/
public class Program
{
    private const string DatabaseFile = "league.db";

    public static void Main(string[] args)
    {
        Console.WriteLine();
        Console.WriteLine("Addison Smith - Gridiron Fantasy League Manager");
        Console.WriteLine("Final Release: fantasy football league manager with SQLite storage");
        Console.WriteLine();

        LeagueDatabase db;
        League league;
        try
        {
            db = new LeagueDatabase(DatabaseFile);
            league = db.LoadLeague("Gridiron Fantasy League");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Could not open the league database: " + ex.Message);
            return;
        }

        if (league.Teams.Count == 0 && league.GetAllPlayers().Count == 0)
        {
            Console.Write("The database is empty. Load the sample league? (Y/N): ");
            string? answer = Console.ReadLine();
            if (answer != null && answer.Trim().ToUpper().StartsWith("Y"))
            {
                SampleData.Load(league);
                db.SaveLeague(league);
                Console.WriteLine("Sample league saved to " + DatabaseFile
                    + ": 4 teams, 26 players, stats for weeks 1 and 2.");
            }
        }
        else
        {
            Console.WriteLine(string.Format("Loaded from {0}: {1} teams, {2} players, {3} matchups.",
                DatabaseFile, league.Teams.Count, league.GetAllPlayers().Count,
                league.GetAllMatchups().Count));
        }
        Console.WriteLine();

        LeagueMenu menu = new LeagueMenu(league, db);
        menu.Run();
    }
}
