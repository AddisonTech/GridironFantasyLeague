/*******************************************************************
* Name: Addison Smith
* Date: 12/6/2026
* Assignment: SDC320 Course Project - Database Implementation (Phase 2)
*
* Top-level container for the season. A League is composed of its
* FantasyTeams, its Matchups, and the free-agent pool of players not on
* any team. It runs the league-wide work: standings, top scorers by
* position, scheduling and playing a week. All three lists are private
* and only changed through League's methods.
*/
public class League
{
    private List<FantasyTeam> _teams;
    private List<Matchup> _matchups;
    private List<Player> _freeAgents;

    public string LeagueName { get; set; }

    public IReadOnlyList<FantasyTeam> Teams
    {
        get { return _teams.AsReadOnly(); }
    }

    public IReadOnlyList<Player> FreeAgents
    {
        get { return _freeAgents.AsReadOnly(); }
    }

    public League(string name)
    {
        LeagueName = name;
        _teams = new List<FantasyTeam>();
        _matchups = new List<Matchup>();
        _freeAgents = new List<Player>();
    }

    //Ids are handed out as one more than the highest id in use, so they
    //keep counting up correctly after a league is loaded from the database
    public int GetNextTeamId()
    {
        return _teams.Count == 0 ? 1 : _teams.Max(t => t.TeamId) + 1;
    }

    public int GetNextPlayerId()
    {
        List<Player> all = GetAllPlayers();
        return all.Count == 0 ? 1 : all.Max(p => p.PlayerId) + 1;
    }

    private int GetNextMatchupId()
    {
        return _matchups.Count == 0 ? 1 : _matchups.Max(m => m.MatchupId) + 1;
    }

    //Every matchup in the league, used when saving to the database
    public IReadOnlyList<Matchup> GetAllMatchups()
    {
        return _matchups.AsReadOnly();
    }

    //Adds a matchup that was loaded from the database
    public void AddLoadedMatchup(Matchup m)
    {
        _matchups.Add(m);
    }

    public void AddTeam(FantasyTeam t)
    {
        _teams.Add(t);
    }

    //Removes a team; its players go to the free-agent pool and all of its
    //matchups are dropped (the database does the same through its foreign keys)
    public bool RemoveTeam(int teamId)
    {
        FantasyTeam? team = FindTeam(teamId);
        if (team == null)
        {
            return false;
        }

        foreach (Player p in team.Roster.ToList())
        {
            team.RemovePlayer(p.PlayerId);
            _freeAgents.Add(p);
        }
        _matchups.RemoveAll(m => m.HomeTeam == team || m.AwayTeam == team);
        _teams.Remove(team);
        return true;
    }

    public FantasyTeam? FindTeam(int teamId)
    {
        return _teams.Find(t => t.TeamId == teamId);
    }

    //Adds a player to the free-agent pool
    public void AddFreeAgent(Player p)
    {
        p.FantasyTeamId = null;
        _freeAgents.Add(p);
    }

    //Moves a free agent onto a team
    public bool SignFreeAgent(int playerId, FantasyTeam team)
    {
        Player? p = _freeAgents.Find(x => x.PlayerId == playerId);
        if (p == null)
        {
            return false;
        }
        _freeAgents.Remove(p);
        team.AddPlayer(p);
        return true;
    }

    //Releases a player from a team to the free-agent pool
    public bool ReleasePlayer(int playerId)
    {
        Player? p = FindPlayer(playerId);
        if (p == null || p.FantasyTeamId == null)
        {
            return false;
        }
        FantasyTeam? team = FindTeam(p.FantasyTeamId.Value);
        if (team == null || !team.RemovePlayer(playerId))
        {
            return false;
        }
        _freeAgents.Add(p);
        return true;
    }

    //Removes a player from the league entirely (team or free agency)
    public bool RemovePlayer(int playerId)
    {
        Player? p = FindPlayer(playerId);
        if (p == null)
        {
            return false;
        }
        if (p.FantasyTeamId != null)
        {
            FantasyTeam? team = FindTeam(p.FantasyTeamId.Value);
            team?.RemovePlayer(playerId);
        }
        _freeAgents.Remove(p);
        return true;
    }

    //Moves a player from their current team to another team (a trade)
    public bool TradePlayer(int playerId, FantasyTeam toTeam)
    {
        Player? p = FindPlayer(playerId);
        if (p == null || p.FantasyTeamId == null || p.FantasyTeamId == toTeam.TeamId)
        {
            return false;
        }
        FantasyTeam? fromTeam = FindTeam(p.FantasyTeamId.Value);
        if (fromTeam == null || !fromTeam.RemovePlayer(playerId))
        {
            return false;
        }
        toTeam.AddPlayer(p);
        return true;
    }

    //Every player in the league, rostered or not
    public List<Player> GetAllPlayers()
    {
        List<Player> all = new List<Player>(_freeAgents);
        foreach (FantasyTeam t in _teams)
        {
            all.AddRange(t.Roster);
        }
        return all;
    }

    public Player? FindPlayer(int playerId)
    {
        return GetAllPlayers().Find(p => p.PlayerId == playerId);
    }

    //Teams sorted by wins, then by total points scored
    public List<FantasyTeam> GetStandings()
    {
        return _teams
            .OrderByDescending(t => t.Wins + t.Ties * 0.5)
            .ThenByDescending(t => t.PointsFor)
            .ToList();
    }

    //Highest scoring players at one position for a week. Each player in
    //the list is scored by its own subclass's CalculatePoints.
    public List<Player> GetTopScorers(string pos, int week, int count)
    {
        return GetAllPlayers()
            .Where(p => p.Position == pos.ToUpper())
            .OrderByDescending(p => p.GetTotalPoints(week))
            .Take(count)
            .ToList();
    }

    //Every matchup for a week
    public List<Matchup> GetMatchups(int week)
    {
        return _matchups.Where(m => m.Week == week).ToList();
    }

    //Schedules the week if needed, then decides every matchup in it
    public List<Matchup> PlayWeek(int week)
    {
        if (GetMatchups(week).Count == 0)
        {
            ScheduleWeek(week);
        }

        List<Matchup> games = GetMatchups(week);
        foreach (Matchup m in games)
        {
            m.Decide();
        }
        return games;
    }

    //Round-robin pairing: rotates every team except the first so each
    //week gives different opponents. With an odd team count one team
    //gets a bye.
    private void ScheduleWeek(int week)
    {
        List<FantasyTeam?> slots = new List<FantasyTeam?>(_teams);
        if (slots.Count % 2 == 1)
        {
            slots.Add(null); //bye
        }

        int n = slots.Count;
        if (n < 2)
        {
            return;
        }

        //Rotate (week - 1) times, keeping slot 0 fixed
        for (int r = 0; r < (week - 1) % (n - 1); r++)
        {
            FantasyTeam? last = slots[n - 1];
            slots.RemoveAt(n - 1);
            slots.Insert(1, last);
        }

        for (int i = 0; i < n / 2; i++)
        {
            FantasyTeam? home = slots[i];
            FantasyTeam? away = slots[n - 1 - i];
            if (home != null && away != null)
            {
                Matchup m = new Matchup(week, home, away);
                m.MatchupId = GetNextMatchupId();
                _matchups.Add(m);
            }
        }
    }
}
