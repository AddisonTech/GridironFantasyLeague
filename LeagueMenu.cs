/*******************************************************************
* Name: Addison Smith
* Date: 12/6/2026
* Assignment: SDC320 Course Project - Database Implementation (Phase 2)
*
* Handles everything the user sees and types: shows the numbered menu,
* validates input, calls League to do the work, and prints the results.
* Every change is saved to the database right after it is made in
* memory (write-through), so nothing is lost when the program closes.
* The input helpers are private because only the menu uses them.
* PrintScoreboard takes a list of IScorable, so the same method ranks
* players or whole teams (interface polymorphism).
*/
public class LeagueMenu
{
    private League _league;
    private LeagueDatabase _db;

    private static readonly string[] Positions = { "QB", "RB", "WR", "TE", "K", "DEF" };

    public LeagueMenu(League league, LeagueDatabase db)
    {
        _league = league;
        _db = db;
    }

    //Main loop - runs until the user picks 0
    public void Run()
    {
        while (true)
        {
            ShowMainMenu();
            int choice = ReadInt("Choose an option: ", 0, 14);
            Console.WriteLine();

            if (choice == 0)
            {
                Console.WriteLine("Goodbye. Your league is saved in " + _db.FilePath + ".");
                return;
            }

            //A database problem prints a message instead of crashing the program
            try
            {
                switch (choice)
                {
                    case 1: AddTeam(); break;
                    case 2: AddPlayer(); break;
                    case 3: ViewRoster(); break;
                    case 4: EnterWeeklyStats(); break;
                    case 5: PlayerBreakdown(); break;
                    case 6: PlayWeek(); break;
                    case 7: ShowStandings(); break;
                    case 8: TopScorers(); break;
                    case 9: TradeOrRelease(); break;
                    case 10: DeleteTeam(); break;
                    case 11: ShowFreeAgents(); break;
                    case 12: DeletePlayer(); break;
                    case 13: DeleteStatLine(); break;
                    case 14: EditTeam(); break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Something went wrong: " + ex.Message);
            }
            Console.WriteLine();
        }
    }

    private void ShowMainMenu()
    {
        Console.WriteLine("==============================================");
        Console.WriteLine("  " + _league.LeagueName + "  (saved in " + _db.FilePath + ")");
        Console.WriteLine("==============================================");
        Console.WriteLine("  1. Add team");
        Console.WriteLine("  2. Add player");
        Console.WriteLine("  3. View roster");
        Console.WriteLine("  4. Enter or correct weekly stats");
        Console.WriteLine("  5. Player point breakdown");
        Console.WriteLine("  6. Play week");
        Console.WriteLine("  7. Standings");
        Console.WriteLine("  8. Top scorers by position");
        Console.WriteLine("  9. Trade, sign or release player");
        Console.WriteLine(" 10. Delete team");
        Console.WriteLine(" 11. View free agents");
        Console.WriteLine(" 12. Delete player from league");
        Console.WriteLine(" 13. Delete a weekly stat line");
        Console.WriteLine(" 14. Rename team or change owner");
        Console.WriteLine("  0. Exit");
    }

    // ----- Menu actions -----

    private void AddTeam()
    {
        string name = ReadText("Team name: ");
        if (_league.Teams.Any(t => t.TeamName.Equals(name, StringComparison.OrdinalIgnoreCase)))
        {
            Console.WriteLine("A team with that name already exists.");
            return;
        }
        string owner = ReadText("Owner name: ");
        FantasyTeam team = new FantasyTeam(_league.GetNextTeamId(), name, owner);
        _league.AddTeam(team);
        _db.InsertTeam(team);
        Console.WriteLine("Added " + team + ".");
    }

    private void AddPlayer()
    {
        string name = ReadText("Player name: ");
        string nflTeam = ReadText("NFL team (e.g. BUF): ").ToUpper();
        string position = ReadPosition();

        Player p = Player.Create(position, _league.GetNextPlayerId(), name, nflTeam, null);

        FantasyTeam? team = PickTeam("Add to which team? (0 = free agent): ", true);
        if (team == null)
        {
            _league.AddFreeAgent(p);
            Console.WriteLine("Added " + p + " as a free agent.");
        }
        else
        {
            team.AddPlayer(p);
            Console.WriteLine("Added " + p + " to " + team.TeamName + ".");
        }
        _db.InsertPlayer(p);
    }

    private void ViewRoster()
    {
        FantasyTeam? team = PickTeam("View which team? ", false);
        if (team == null)
        {
            return;
        }

        Console.WriteLine();
        Console.WriteLine(team);
        if (team.Roster.Count == 0)
        {
            Console.WriteLine("   (no players)");
            return;
        }

        //Group by position in the usual lineup order
        foreach (string pos in Positions)
        {
            foreach (Player p in team.Roster.Where(x => x.Position == pos))
            {
                Console.WriteLine(string.Format("   [{0,3}] {1}", p.PlayerId, p));
            }
        }
    }

    private void EnterWeeklyStats()
    {
        Player? p = PickPlayer();
        if (p == null)
        {
            return;
        }
        int week = ReadInt("Week (1-18): ", 1, 18);

        //Start from the existing line so a correction keeps the other stats
        WeeklyStat? existing = p.GetStat(week);
        WeeklyStat stat = new WeeklyStat(p.PlayerId, week);

        Console.WriteLine("Enter " + p.Position + " stats for " + p.Name
            + " (press Enter to keep the value shown):");

        //Each position decides which stats it needs (RelevantStats)
        foreach (string field in p.RelevantStats)
        {
            int current = existing == null ? 0 : existing.Get(field);
            int value = ReadIntOrDefault("   " + field + " [" + current + "]: ", current, -99, 999);
            stat.Set(field, value);
        }

        p.AddStat(stat);
        _db.UpsertStat(stat);
        Console.WriteLine("Saved. " + p.Name + " scored "
            + p.GetTotalPoints(week).ToString("F2") + " points in week " + week + ".");
    }

    private void PlayerBreakdown()
    {
        Player? p = PickPlayer();
        if (p == null)
        {
            return;
        }
        int week = ReadInt("Week (1-18): ", 1, 18);
        Console.WriteLine();
        Console.WriteLine(p.GetScoreSummary(week));
    }

    private void PlayWeek()
    {
        if (_league.Teams.Count < 2)
        {
            Console.WriteLine("You need at least two teams to play a week.");
            return;
        }

        int week = ReadInt("Week to play (1-18): ", 1, 18);
        List<Matchup> games = _league.PlayWeek(week);
        _db.SaveWeekResults(games);

        Console.WriteLine();
        Console.WriteLine("----- Week " + week + " Results -----");
        foreach (Matchup m in games)
        {
            Console.WriteLine(m);
        }

        //Teams ranked through IScorable
        Console.WriteLine();
        PrintScoreboard(_league.Teams, week, "Week " + week + " Team Scores");

        //Players ranked through the same method and the same interface
        Console.WriteLine();
        PrintScoreboard(_league.GetAllPlayers().Where(p => p.FantasyTeamId != null)
            .OrderByDescending(p => p.GetTotalPoints(week)).Take(5), week,
            "Week " + week + " Top 5 Players");
    }

    private void ShowStandings()
    {
        Console.WriteLine("----- " + _league.LeagueName + " Standings -----");
        Console.WriteLine(string.Format("{0,-4} {1,-24} {2,-16} {3,8} {4,10}",
            "Rank", "Team", "Owner", "W-L-T", "Points"));

        int rank = 1;
        foreach (FantasyTeam t in _league.GetStandings())
        {
            Console.WriteLine(string.Format("{0,-4} {1,-24} {2,-16} {3,8} {4,10:F2}",
                rank++, t.TeamName, t.OwnerName,
                t.Wins + "-" + t.Losses + "-" + t.Ties, t.PointsFor));
        }
    }

    private void TopScorers()
    {
        string pos = ReadPosition();
        int week = ReadInt("Week (1-18): ", 1, 18);
        List<Player> top = _league.GetTopScorers(pos, week, 5);

        Console.WriteLine();
        if (top.Count == 0)
        {
            Console.WriteLine("No " + pos + " players in the league.");
            return;
        }
        PrintScoreboard(top, week, "Top " + pos + " Scorers, Week " + week);
    }

    private void TradeOrRelease()
    {
        Console.WriteLine("  1. Trade a player to another team");
        Console.WriteLine("  2. Sign a free agent");
        Console.WriteLine("  3. Release a player");
        int choice = ReadInt("Choose: ", 1, 3);

        if (choice == 2)
        {
            if (_league.FreeAgents.Count == 0)
            {
                Console.WriteLine("There are no free agents.");
                return;
            }
            ShowFreeAgents();
            int id = ReadInt("Player id to sign: ", 1, int.MaxValue);
            FantasyTeam? team = PickTeam("Sign to which team? ", false);
            if (team != null && _league.SignFreeAgent(id, team))
            {
                _db.UpdatePlayer(_league.FindPlayer(id)!);
                Console.WriteLine("Signed to " + team.TeamName + ".");
            }
            else
            {
                Console.WriteLine("That player is not a free agent.");
            }
            return;
        }

        Player? p = PickPlayer();
        if (p == null)
        {
            return;
        }

        if (choice == 1)
        {
            FantasyTeam? toTeam = PickTeam("Trade to which team? ", false);
            if (toTeam != null && _league.TradePlayer(p.PlayerId, toTeam))
            {
                _db.UpdatePlayer(p);
                Console.WriteLine(p.Name + " now plays for " + toTeam.TeamName + ".");
            }
            else
            {
                Console.WriteLine("Trade not made. The player must be on a different team.");
            }
        }
        else
        {
            if (_league.ReleasePlayer(p.PlayerId))
            {
                _db.UpdatePlayer(p);
                Console.WriteLine(p.Name + " was released to free agency.");
            }
            else
            {
                Console.WriteLine(p.Name + " is not on a team.");
            }
        }
    }

    private void DeleteTeam()
    {
        FantasyTeam? team = PickTeam("Delete which team? ", false);
        if (team == null)
        {
            return;
        }
        string confirm = ReadText("Type YES to delete " + team.TeamName + ": ");
        if (confirm == "YES" && _league.RemoveTeam(team.TeamId))
        {
            _db.DeleteTeam(team.TeamId);
            Console.WriteLine(team.TeamName + " was deleted. Its players are now free agents.");
        }
        else
        {
            Console.WriteLine("Delete cancelled.");
        }
    }

    private void ShowFreeAgents()
    {
        Console.WriteLine("----- Free Agents -----");
        if (_league.FreeAgents.Count == 0)
        {
            Console.WriteLine("   (none)");
            return;
        }
        foreach (Player p in _league.FreeAgents)
        {
            Console.WriteLine(string.Format("   [{0,3}] {1}", p.PlayerId, p));
        }
    }

    private void DeletePlayer()
    {
        Player? p = PickPlayer();
        if (p == null)
        {
            return;
        }
        string confirm = ReadText("Type YES to delete " + p.Name + " and all of their stats: ");
        if (confirm == "YES" && _league.RemovePlayer(p.PlayerId))
        {
            _db.DeletePlayer(p.PlayerId);
            Console.WriteLine(p.Name + " was deleted from the league.");
        }
        else
        {
            Console.WriteLine("Delete cancelled.");
        }
    }

    private void DeleteStatLine()
    {
        Player? p = PickPlayer();
        if (p == null)
        {
            return;
        }
        int week = ReadInt("Week to delete (1-18): ", 1, 18);
        if (p.RemoveStat(week))
        {
            _db.DeleteStat(p.PlayerId, week);
            Console.WriteLine("Deleted " + p.Name + "'s week " + week + " stats.");
        }
        else
        {
            Console.WriteLine(p.Name + " has no stats for week " + week + ".");
        }
    }

    private void EditTeam()
    {
        FantasyTeam? team = PickTeam("Edit which team? ", false);
        if (team == null)
        {
            return;
        }

        string name = ReadTextOrDefault("New team name [" + team.TeamName + "]: ", team.TeamName);
        if (!name.Equals(team.TeamName, StringComparison.OrdinalIgnoreCase)
            && _league.Teams.Any(t => t.TeamName.Equals(name, StringComparison.OrdinalIgnoreCase)))
        {
            Console.WriteLine("A team with that name already exists.");
            return;
        }
        string owner = ReadTextOrDefault("New owner [" + team.OwnerName + "]: ", team.OwnerName);

        team.TeamName = name;
        team.OwnerName = owner;
        _db.UpdateTeam(team);
        Console.WriteLine("Saved: " + team + ".");
    }

    // ----- Shared output -----

    //Ranks anything that implements IScorable - teams or players
    private void PrintScoreboard(IEnumerable<IScorable> items, int week, string title)
    {
        Console.WriteLine("----- " + title + " -----");
        int rank = 1;
        foreach (IScorable item in items.OrderByDescending(i => i.GetTotalPoints(week)))
        {
            Console.WriteLine(string.Format("{0,2}. {1,-40} {2,7:F2}",
                rank++, item.ToString(), item.GetTotalPoints(week)));
        }
    }

    // ----- Input helpers -----

    private FantasyTeam? PickTeam(string prompt, bool allowNone)
    {
        if (_league.Teams.Count == 0)
        {
            Console.WriteLine("There are no teams yet.");
            return null;
        }
        foreach (FantasyTeam t in _league.Teams)
        {
            Console.WriteLine(string.Format("   {0}. {1}", t.TeamId, t));
        }

        while (true)
        {
            int id = ReadInt(prompt, allowNone ? 0 : 1, int.MaxValue);
            if (allowNone && id == 0)
            {
                return null;
            }
            FantasyTeam? team = _league.FindTeam(id);
            if (team != null)
            {
                return team;
            }
            Console.WriteLine("No team with that number.");
        }
    }

    private Player? PickPlayer()
    {
        List<Player> all = _league.GetAllPlayers().OrderBy(p => p.PlayerId).ToList();
        if (all.Count == 0)
        {
            Console.WriteLine("There are no players yet.");
            return null;
        }
        foreach (Player p in all)
        {
            string team = p.FantasyTeamId == null ? "Free agent"
                : _league.FindTeam(p.FantasyTeamId.Value)!.TeamName;
            Console.WriteLine(string.Format("   [{0,3}] {1,-36} {2}", p.PlayerId, p, team));
        }

        while (true)
        {
            int id = ReadInt("Player id: ", 1, int.MaxValue);
            Player? p = _league.FindPlayer(id);
            if (p != null)
            {
                return p;
            }
            Console.WriteLine("No player with that id.");
        }
    }

    private string ReadPosition()
    {
        while (true)
        {
            string pos = ReadText("Position (QB, RB, WR, TE, K, DEF): ").ToUpper();
            if (Positions.Contains(pos))
            {
                return pos;
            }
            Console.WriteLine("Enter one of QB, RB, WR, TE, K or DEF.");
        }
    }

    //Re-prompts until a whole number between min and max is entered
    private int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (input == null)
            {
                //End of input stream - exit cleanly instead of looping forever
                Environment.Exit(0);
            }
            if (int.TryParse(input.Trim(), out int value) && value >= min && value <= max)
            {
                return value;
            }
            Console.WriteLine("Enter a whole number from " + min
                + (max == int.MaxValue ? " up." : " to " + max + "."));
        }
    }

    //Same as ReadInt, but a blank entry keeps the default value
    private int ReadIntOrDefault(string prompt, int defaultValue, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (input == null)
            {
                Environment.Exit(0);
            }
            if (input.Trim() == "")
            {
                return defaultValue;
            }
            if (int.TryParse(input.Trim(), out int value) && value >= min && value <= max)
            {
                return value;
            }
            Console.WriteLine("Enter a whole number from " + min + " to " + max + ".");
        }
    }

    //Returns the typed text, or the default if the entry is blank
    private string ReadTextOrDefault(string prompt, string defaultValue)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        if (input == null)
        {
            Environment.Exit(0);
        }
        return input.Trim() == "" ? defaultValue : input.Trim();
    }

    //Re-prompts until non-blank text is entered
    private string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (input == null)
            {
                Environment.Exit(0);
            }
            if (input.Trim() != "")
            {
                return input.Trim();
            }
            Console.WriteLine("This can't be blank.");
        }
    }
}
