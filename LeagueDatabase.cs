/*******************************************************************
* Name: Addison Smith
* Date: 12/6/2026
* Assignment: SDC320 Course Project - Database Implementation (Phase 2)
*
* Handles all SQLite access for the application so no other class
* writes SQL. It creates the four tables (Teams, Players, WeeklyStats,
* Matchups) if they don't exist, performs Create, Read, Update and
* Delete operations on each table, loads a saved League at startup, and
* saves new data as the user makes changes.
*
* Every value is passed as a SQL parameter, never pasted into the SQL
* text. Each public method opens its own connection in a using block
* so the database file is never left open, and multi-row saves run
* inside a transaction so they save completely or not at all. Foreign
* keys are turned on for every connection so the table relationships
* in the design are enforced by the database itself.
*
* Uses the Microsoft.Data.Sqlite package.
*/
using Microsoft.Data.Sqlite;

public class LeagueDatabase
{
    private string _connectionString;

    public string FilePath { get; private set; }

    //Builds the connection string and makes sure the tables exist. SQLite
    //creates the database file the first time a connection opens it.
    public LeagueDatabase(string dbPath)
    {
        FilePath = dbPath;
        _connectionString = "Data Source=" + dbPath;
        CreateTables();
    }

    // ----- Connection and schema -----

    //Opens a connection with foreign key enforcement turned on
    private SqliteConnection Open()
    {
        SqliteConnection conn = new SqliteConnection(_connectionString);
        conn.Open();
        using (SqliteCommand cmd = conn.CreateCommand())
        {
            cmd.CommandText = "PRAGMA foreign_keys = ON;";
            cmd.ExecuteNonQuery();
        }
        return conn;
    }

    //Creates a command, attaching the transaction when there is one
    private static SqliteCommand NewCommand(SqliteConnection conn,
        SqliteTransaction? tx, string sql)
    {
        SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        if (tx != null)
        {
            cmd.Transaction = tx;
        }
        return cmd;
    }

    public void CreateTables()
    {
        //WeeklyStats gets one INTEGER column per stat in WeeklyStat.StatFields
        string statColumns = string.Join("\n",
            WeeklyStat.StatFields.Select(f => "   ," + f + " INTEGER NOT NULL DEFAULT 0"));

        string sql =
            "CREATE TABLE IF NOT EXISTS Teams (\n"
            + "   TeamId INTEGER PRIMARY KEY AUTOINCREMENT\n"
            + "   ,TeamName TEXT NOT NULL UNIQUE\n"
            + "   ,OwnerName TEXT NOT NULL\n"
            + "   ,Wins INTEGER NOT NULL DEFAULT 0\n"
            + "   ,Losses INTEGER NOT NULL DEFAULT 0\n"
            + "   ,Ties INTEGER NOT NULL DEFAULT 0\n"
            + "   ,PointsFor REAL NOT NULL DEFAULT 0);\n"
            + "\n"
            + "CREATE TABLE IF NOT EXISTS Players (\n"
            + "   PlayerId INTEGER PRIMARY KEY AUTOINCREMENT\n"
            + "   ,Name TEXT NOT NULL\n"
            + "   ,NflTeam TEXT NOT NULL\n"
            + "   ,Position TEXT NOT NULL CHECK (Position IN ('QB','RB','WR','TE','K','DEF'))\n"
            + "   ,TeamId INTEGER NULL REFERENCES Teams(TeamId) ON DELETE SET NULL);\n"
            + "\n"
            + "CREATE TABLE IF NOT EXISTS WeeklyStats (\n"
            + "   StatId INTEGER PRIMARY KEY AUTOINCREMENT\n"
            + "   ,PlayerId INTEGER NOT NULL REFERENCES Players(PlayerId) ON DELETE CASCADE\n"
            + "   ,Week INTEGER NOT NULL CHECK (Week BETWEEN 1 AND 18)\n"
            + statColumns + "\n"
            + "   ,UNIQUE (PlayerId, Week));\n"
            + "\n"
            + "CREATE TABLE IF NOT EXISTS Matchups (\n"
            + "   MatchupId INTEGER PRIMARY KEY AUTOINCREMENT\n"
            + "   ,Week INTEGER NOT NULL CHECK (Week BETWEEN 1 AND 18)\n"
            + "   ,HomeTeamId INTEGER NOT NULL REFERENCES Teams(TeamId) ON DELETE CASCADE\n"
            + "   ,AwayTeamId INTEGER NOT NULL REFERENCES Teams(TeamId) ON DELETE CASCADE\n"
            + "   ,HomeScore REAL NOT NULL DEFAULT 0\n"
            + "   ,AwayScore REAL NOT NULL DEFAULT 0\n"
            + "   ,Completed INTEGER NOT NULL DEFAULT 0\n"
            + "   ,CHECK (AwayTeamId <> HomeTeamId));";

        using (SqliteConnection conn = Open())
        using (SqliteCommand cmd = NewCommand(conn, null, sql))
        {
            cmd.ExecuteNonQuery();
        }
    }

    // ----- Teams -----

    //Create: inserts a team with the id the League assigned; returns the id
    public int InsertTeam(FantasyTeam t)
    {
        using (SqliteConnection conn = Open())
        {
            return InsertTeam(conn, null, t);
        }
    }

    private int InsertTeam(SqliteConnection conn, SqliteTransaction? tx, FantasyTeam t)
    {
        using (SqliteCommand cmd = NewCommand(conn, tx,
            "INSERT INTO Teams (TeamId, TeamName, OwnerName, Wins, Losses, Ties, PointsFor) "
            + "VALUES (@id, @name, @owner, @wins, @losses, @ties, @pf)"))
        {
            AddTeamParameters(cmd, t);
            cmd.ExecuteNonQuery();
        }
        return t.TeamId;
    }

    //Read: every team, record included
    public List<FantasyTeam> GetTeams()
    {
        List<FantasyTeam> teams = new List<FantasyTeam>();
        using (SqliteConnection conn = Open())
        using (SqliteCommand cmd = NewCommand(conn, null,
            "SELECT TeamId, TeamName, OwnerName, Wins, Losses, Ties, PointsFor "
            + "FROM Teams ORDER BY TeamId"))
        using (SqliteDataReader rdr = cmd.ExecuteReader())
        {
            while (rdr.Read())
            {
                teams.Add(new FantasyTeam(rdr.GetInt32(0), rdr.GetString(1),
                    rdr.GetString(2), rdr.GetInt32(3), rdr.GetInt32(4),
                    rdr.GetInt32(5), rdr.GetDouble(6)));
            }
        }
        return teams;
    }

    //Update: name, owner and record
    public void UpdateTeam(FantasyTeam t)
    {
        using (SqliteConnection conn = Open())
        {
            UpdateTeam(conn, null, t);
        }
    }

    private void UpdateTeam(SqliteConnection conn, SqliteTransaction? tx, FantasyTeam t)
    {
        using (SqliteCommand cmd = NewCommand(conn, tx,
            "UPDATE Teams SET TeamName = @name, OwnerName = @owner, Wins = @wins, "
            + "Losses = @losses, Ties = @ties, PointsFor = @pf WHERE TeamId = @id"))
        {
            AddTeamParameters(cmd, t);
            cmd.ExecuteNonQuery();
        }
    }

    //Delete: the foreign keys turn the team's players into free agents
    //(SET NULL) and remove its matchups (CASCADE)
    public bool DeleteTeam(int teamId)
    {
        using (SqliteConnection conn = Open())
        using (SqliteCommand cmd = NewCommand(conn, null,
            "DELETE FROM Teams WHERE TeamId = @id"))
        {
            cmd.Parameters.AddWithValue("@id", teamId);
            return cmd.ExecuteNonQuery() > 0;
        }
    }

    private static void AddTeamParameters(SqliteCommand cmd, FantasyTeam t)
    {
        cmd.Parameters.AddWithValue("@id", t.TeamId);
        cmd.Parameters.AddWithValue("@name", t.TeamName);
        cmd.Parameters.AddWithValue("@owner", t.OwnerName);
        cmd.Parameters.AddWithValue("@wins", t.Wins);
        cmd.Parameters.AddWithValue("@losses", t.Losses);
        cmd.Parameters.AddWithValue("@ties", t.Ties);
        cmd.Parameters.AddWithValue("@pf", t.PointsFor);
    }

    // ----- Players -----

    //Create: inserts a player with the id the League assigned; returns the id
    public int InsertPlayer(Player p)
    {
        using (SqliteConnection conn = Open())
        {
            return InsertPlayer(conn, null, p);
        }
    }

    private int InsertPlayer(SqliteConnection conn, SqliteTransaction? tx, Player p)
    {
        using (SqliteCommand cmd = NewCommand(conn, tx,
            "INSERT INTO Players (PlayerId, Name, NflTeam, Position, TeamId) "
            + "VALUES (@id, @name, @nfl, @pos, @teamId)"))
        {
            AddPlayerParameters(cmd, p);
            cmd.ExecuteNonQuery();
        }
        return p.PlayerId;
    }

    //Read: every player. Player.Create turns each row into the right
    //subclass (Quarterback, Kicker, and so on), so the rest of the program
    //never has to check position codes.
    public List<Player> GetPlayers()
    {
        List<Player> players = new List<Player>();
        using (SqliteConnection conn = Open())
        using (SqliteCommand cmd = NewCommand(conn, null,
            "SELECT PlayerId, Name, NflTeam, Position, TeamId FROM Players ORDER BY PlayerId"))
        using (SqliteDataReader rdr = cmd.ExecuteReader())
        {
            while (rdr.Read())
            {
                int? teamId = rdr.IsDBNull(4) ? null : rdr.GetInt32(4);
                players.Add(Player.Create(rdr.GetString(3), rdr.GetInt32(0),
                    rdr.GetString(1), rdr.GetString(2), teamId));
            }
        }
        return players;
    }

    //Update: name, NFL team and fantasy team (a trade, signing or release)
    public void UpdatePlayer(Player p)
    {
        using (SqliteConnection conn = Open())
        using (SqliteCommand cmd = NewCommand(conn, null,
            "UPDATE Players SET Name = @name, NflTeam = @nfl, Position = @pos, "
            + "TeamId = @teamId WHERE PlayerId = @id"))
        {
            AddPlayerParameters(cmd, p);
            cmd.ExecuteNonQuery();
        }
    }

    //Delete: the foreign key removes the player's stat lines too (CASCADE)
    public bool DeletePlayer(int playerId)
    {
        using (SqliteConnection conn = Open())
        using (SqliteCommand cmd = NewCommand(conn, null,
            "DELETE FROM Players WHERE PlayerId = @id"))
        {
            cmd.Parameters.AddWithValue("@id", playerId);
            return cmd.ExecuteNonQuery() > 0;
        }
    }

    private static void AddPlayerParameters(SqliteCommand cmd, Player p)
    {
        cmd.Parameters.AddWithValue("@id", p.PlayerId);
        cmd.Parameters.AddWithValue("@name", p.Name);
        cmd.Parameters.AddWithValue("@nfl", p.NflTeam);
        cmd.Parameters.AddWithValue("@pos", p.Position);
        //A free agent has no team, which is stored as NULL
        cmd.Parameters.AddWithValue("@teamId",
            p.FantasyTeamId.HasValue ? (object)p.FantasyTeamId.Value : DBNull.Value);
    }

    // ----- Weekly stats -----

    //Create or Update: one stat line per player per week, so entering a
    //week that already exists corrects it instead of adding a duplicate
    public void UpsertStat(WeeklyStat s)
    {
        using (SqliteConnection conn = Open())
        {
            UpsertStat(conn, null, s);
        }
    }

    private void UpsertStat(SqliteConnection conn, SqliteTransaction? tx, WeeklyStat s)
    {
        string[] fields = WeeklyStat.StatFields;
        string sql =
            "INSERT INTO WeeklyStats (PlayerId, Week, " + string.Join(", ", fields) + ") "
            + "VALUES (@playerId, @week, " + string.Join(", ", fields.Select(f => "@" + f)) + ") "
            + "ON CONFLICT (PlayerId, Week) DO UPDATE SET "
            + string.Join(", ", fields.Select(f => f + " = excluded." + f));

        using (SqliteCommand cmd = NewCommand(conn, tx, sql))
        {
            cmd.Parameters.AddWithValue("@playerId", s.PlayerId);
            cmd.Parameters.AddWithValue("@week", s.Week);
            foreach (string f in fields)
            {
                cmd.Parameters.AddWithValue("@" + f, s.Get(f));
            }
            cmd.ExecuteNonQuery();
        }

        //Keep the object's StatId in step with the database
        using (SqliteCommand cmd = NewCommand(conn, tx,
            "SELECT StatId FROM WeeklyStats WHERE PlayerId = @playerId AND Week = @week"))
        {
            cmd.Parameters.AddWithValue("@playerId", s.PlayerId);
            cmd.Parameters.AddWithValue("@week", s.Week);
            s.StatId = Convert.ToInt32(cmd.ExecuteScalar());
        }
    }

    //Read: every stat line for one player
    public List<WeeklyStat> GetStats(int playerId)
    {
        return ReadStats("WHERE PlayerId = @playerId", playerId);
    }

    //Read: every stat line in the database (used when loading the league)
    public List<WeeklyStat> GetAllStats()
    {
        return ReadStats("", null);
    }

    private List<WeeklyStat> ReadStats(string where, int? playerId)
    {
        List<WeeklyStat> stats = new List<WeeklyStat>();
        string[] fields = WeeklyStat.StatFields;
        string sql = "SELECT StatId, PlayerId, Week, " + string.Join(", ", fields)
            + " FROM WeeklyStats " + where + " ORDER BY PlayerId, Week";

        using (SqliteConnection conn = Open())
        using (SqliteCommand cmd = NewCommand(conn, null, sql))
        {
            if (playerId.HasValue)
            {
                cmd.Parameters.AddWithValue("@playerId", playerId.Value);
            }
            using (SqliteDataReader rdr = cmd.ExecuteReader())
            {
                while (rdr.Read())
                {
                    WeeklyStat s = new WeeklyStat(rdr.GetInt32(1), rdr.GetInt32(2));
                    s.StatId = rdr.GetInt32(0);
                    for (int i = 0; i < fields.Length; i++)
                    {
                        s.Set(fields[i], rdr.GetInt32(3 + i));
                    }
                    stats.Add(s);
                }
            }
        }
        return stats;
    }

    //Delete: one player's stat line for one week
    public bool DeleteStat(int playerId, int week)
    {
        using (SqliteConnection conn = Open())
        using (SqliteCommand cmd = NewCommand(conn, null,
            "DELETE FROM WeeklyStats WHERE PlayerId = @playerId AND Week = @week"))
        {
            cmd.Parameters.AddWithValue("@playerId", playerId);
            cmd.Parameters.AddWithValue("@week", week);
            return cmd.ExecuteNonQuery() > 0;
        }
    }

    // ----- Matchups -----

    //Create: inserts a matchup with the id the League assigned
    public int InsertMatchup(Matchup m)
    {
        using (SqliteConnection conn = Open())
        {
            SaveMatchup(conn, null, m);
        }
        return m.MatchupId;
    }

    //Update: stores the final scores once a matchup is decided
    public void UpdateMatchup(Matchup m)
    {
        using (SqliteConnection conn = Open())
        {
            SaveMatchup(conn, null, m);
        }
    }

    //Inserts a new matchup or updates the scores of one already saved
    private void SaveMatchup(SqliteConnection conn, SqliteTransaction? tx, Matchup m)
    {
        using (SqliteCommand cmd = NewCommand(conn, tx,
            "INSERT INTO Matchups (MatchupId, Week, HomeTeamId, AwayTeamId, HomeScore, AwayScore, Completed) "
            + "VALUES (@id, @week, @home, @away, @hs, @as, @done) "
            + "ON CONFLICT (MatchupId) DO UPDATE SET HomeScore = excluded.HomeScore, "
            + "AwayScore = excluded.AwayScore, Completed = excluded.Completed"))
        {
            cmd.Parameters.AddWithValue("@id", m.MatchupId);
            cmd.Parameters.AddWithValue("@week", m.Week);
            cmd.Parameters.AddWithValue("@home", m.HomeTeam.TeamId);
            cmd.Parameters.AddWithValue("@away", m.AwayTeam.TeamId);
            cmd.Parameters.AddWithValue("@hs", m.HomeScore);
            cmd.Parameters.AddWithValue("@as", m.AwayScore);
            cmd.Parameters.AddWithValue("@done", m.Completed ? 1 : 0);
            cmd.ExecuteNonQuery();
        }
    }

    //Read: matchups, rebuilt with references to the league's teams. Pass a
    //week to get one week, or null for the whole season.
    public List<Matchup> GetMatchups(League league, int? week)
    {
        List<Matchup> matchups = new List<Matchup>();
        string sql = "SELECT MatchupId, Week, HomeTeamId, AwayTeamId, HomeScore, AwayScore, Completed "
            + "FROM Matchups" + (week.HasValue ? " WHERE Week = @week" : "") + " ORDER BY MatchupId";

        using (SqliteConnection conn = Open())
        using (SqliteCommand cmd = NewCommand(conn, null, sql))
        {
            if (week.HasValue)
            {
                cmd.Parameters.AddWithValue("@week", week.Value);
            }
            using (SqliteDataReader rdr = cmd.ExecuteReader())
            {
                while (rdr.Read())
                {
                    FantasyTeam? home = league.FindTeam(rdr.GetInt32(2));
                    FantasyTeam? away = league.FindTeam(rdr.GetInt32(3));
                    if (home != null && away != null)
                    {
                        matchups.Add(new Matchup(rdr.GetInt32(0), rdr.GetInt32(1),
                            home, away, rdr.GetDouble(4), rdr.GetDouble(5),
                            rdr.GetInt64(6) != 0));
                    }
                }
            }
        }
        return matchups;
    }

    // ----- Whole-league operations -----

    //Saves a played week: every matchup and both teams' records, in one
    //transaction so a crash can't leave a score saved without the record
    public void SaveWeekResults(List<Matchup> games)
    {
        using (SqliteConnection conn = Open())
        using (SqliteTransaction tx = conn.BeginTransaction())
        {
            foreach (Matchup m in games)
            {
                SaveMatchup(conn, tx, m);
                UpdateTeam(conn, tx, m.HomeTeam);
                UpdateTeam(conn, tx, m.AwayTeam);
            }
            tx.Commit();
        }
    }

    //Saves an entire league (used for the sample league) in one transaction
    public void SaveLeague(League league)
    {
        using (SqliteConnection conn = Open())
        using (SqliteTransaction tx = conn.BeginTransaction())
        {
            foreach (FantasyTeam t in league.Teams)
            {
                InsertTeam(conn, tx, t);
            }
            foreach (Player p in league.GetAllPlayers())
            {
                InsertPlayer(conn, tx, p);
                foreach (WeeklyStat s in p.StatLines)
                {
                    UpsertStat(conn, tx, s);
                }
            }
            foreach (Matchup m in league.GetAllMatchups())
            {
                SaveMatchup(conn, tx, m);
            }
            tx.Commit();
        }
    }

    //Builds a League from everything in the database: teams, players with
    //their stat lines, rosters, free agents and matchups
    public League LoadLeague(string leagueName)
    {
        League league = new League(leagueName);

        foreach (FantasyTeam t in GetTeams())
        {
            league.AddTeam(t);
        }

        //Group stat lines by player so each player gets its own
        Dictionary<int, List<WeeklyStat>> statsByPlayer = GetAllStats()
            .GroupBy(s => s.PlayerId)
            .ToDictionary(g => g.Key, g => g.ToList());

        foreach (Player p in GetPlayers())
        {
            if (statsByPlayer.TryGetValue(p.PlayerId, out List<WeeklyStat>? lines))
            {
                foreach (WeeklyStat s in lines)
                {
                    p.AddStat(s);
                }
            }

            FantasyTeam? team = p.FantasyTeamId.HasValue
                ? league.FindTeam(p.FantasyTeamId.Value) : null;
            if (team != null)
            {
                team.AddPlayer(p);
            }
            else
            {
                league.AddFreeAgent(p);
            }
        }

        foreach (Matchup m in GetMatchups(league, null))
        {
            league.AddLoadedMatchup(m);
        }

        return league;
    }
}
