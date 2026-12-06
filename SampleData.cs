/*******************************************************************
* Name: Addison Smith
* Date: 12/6/2026
* Assignment: SDC320 Course Project - Database Implementation (Phase 2)
*
* Loads a sample league so the application can be tried right away:
* four teams with six players each (one per position) and stat lines
* for weeks 1 and 2. The stat lines are made-up sample numbers for
* demonstration, not real game results. This class is static because
* it only provides a helper method and is never instantiated.
*/
public static class SampleData
{
    public static void Load(League league)
    {
        string[,] teams =
        {
            { "Honea Path Hornets", "Addison Smith" },
            { "Upstate Outlaws", "Jordan Reed" },
            { "Palmetto Punishers", "Casey Moore" },
            { "Anderson Avalanche", "Taylor Brooks" }
        };

        //One row per team: QB, RB, WR, TE, K, DEF (name|NFL team)
        string[,] rosters =
        {
            { "Josh Allen|BUF", "Bijan Robinson|ATL", "Ja'Marr Chase|CIN", "Brock Bowers|LV", "Brandon Aubrey|DAL", "Steelers D/ST|PIT" },
            { "Lamar Jackson|BAL", "Saquon Barkley|PHI", "Justin Jefferson|MIN", "Trey McBride|ARI", "Cameron Dicker|LAC", "Eagles D/ST|PHI" },
            { "Jalen Hurts|PHI", "Jahmyr Gibbs|DET", "CeeDee Lamb|DAL", "George Kittle|SF", "Jake Bates|DET", "Broncos D/ST|DEN" },
            { "Patrick Mahomes|KC", "Derrick Henry|BAL", "Puka Nacua|LAR", "Travis Kelce|KC", "Harrison Butker|KC", "Ravens D/ST|BAL" }
        };
        string[] positions = { "QB", "RB", "WR", "TE", "K", "DEF" };

        for (int t = 0; t < 4; t++)
        {
            FantasyTeam team = new FantasyTeam(league.GetNextTeamId(), teams[t, 0], teams[t, 1]);
            league.AddTeam(team);

            for (int p = 0; p < 6; p++)
            {
                string[] parts = rosters[t, p].Split('|');
                Player player = Player.Create(positions[p], league.GetNextPlayerId(),
                    parts[0], parts[1], null);
                team.AddPlayer(player);

                //Two weeks of sample stats, varied by team and week
                for (int week = 1; week <= 2; week++)
                {
                    player.AddStat(BuildStat(player, week, t));
                }
            }
        }

        //Two free agents to sign or trade for
        league.AddFreeAgent(Player.Create("RB", league.GetNextPlayerId(), "Kyren Williams", "LAR", null));
        league.AddFreeAgent(Player.Create("WR", league.GetNextPlayerId(), "Amon-Ra St. Brown", "DET", null));
    }

    //Builds a sample stat line that fits the player's position
    private static WeeklyStat BuildStat(Player p, int week, int seed)
    {
        WeeklyStat s = new WeeklyStat(p.PlayerId, week);
        int v = (seed * 7 + week * 5) % 11;   //0-10, gives each team different numbers

        switch (p.Position)
        {
            case "QB":
                s.PassYards = 215 + v * 14;
                s.PassTDs = 1 + v % 3;
                s.Interceptions = v % 4 == 0 ? 1 : 0;
                s.RushYards = 10 + v * 4;
                s.RushTDs = v % 5 == 2 ? 1 : 0;
                break;
            case "RB":
                s.RushYards = 55 + v * 9;
                s.RushTDs = v % 3 == 0 ? 0 : 1;
                s.Receptions = 2 + v % 4;
                s.RecYards = 12 + v * 3;
                s.FumblesLost = v == 7 ? 1 : 0;
                break;
            case "WR":
                s.Receptions = 4 + v % 5;
                s.RecYards = 60 + v * 8;
                s.RecTDs = v % 3 == 1 ? 1 : 0;
                break;
            case "TE":
                s.Receptions = 3 + v % 4;
                s.RecYards = 35 + v * 5;
                s.RecTDs = v % 4 == 2 ? 1 : 0;
                break;
            case "K":
                s.Fg0To39 = 1 + v % 2;
                s.Fg40To49 = v % 3 == 0 ? 1 : 0;
                s.Fg50Plus = v % 4 == 1 ? 1 : 0;
                s.FgMissed = v % 5 == 3 ? 1 : 0;
                s.XpMade = 1 + v % 4;
                break;
            case "DEF":
                s.Sacks = 1 + v % 5;
                s.DefInterceptions = v % 3 == 0 ? 1 : 0;
                s.FumbleRecoveries = v % 4 == 1 ? 1 : 0;
                s.DefTDs = v == 9 ? 1 : 0;
                s.PointsAllowed = 10 + v * 2;
                break;
        }
        return s;
    }
}
