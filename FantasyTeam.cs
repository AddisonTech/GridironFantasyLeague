/*******************************************************************
* Name: Addison Smith
* Date: 12/6/2026
* Assignment: SDC320 Course Project - Database Implementation (Phase 2)
*
* Represents one fantasy team in the league. A team is composed of its
* roster of Player objects, which is kept private and only changed
* through AddPlayer and RemovePlayer; Roster gives outside code a
* read-only view. The win/loss record and points scored can only be
* changed through RecordResult. Implements IScorable, so a team's
* weekly score is the total of its players' scores, and each player
* scores through its own CalculatePoints (polymorphism).
*/
public class FantasyTeam : IScorable
{
    private List<Player> _roster;

    public int TeamId { get; private set; }
    public string TeamName { get; set; }
    public string OwnerName { get; set; }
    public int Wins { get; private set; }
    public int Losses { get; private set; }
    public int Ties { get; private set; }

    //Total points scored in completed matchups, used as the standings tiebreaker
    public double PointsFor { get; private set; }

    public IReadOnlyList<Player> Roster
    {
        get { return _roster.AsReadOnly(); }
    }

    //New team - record starts at 0-0-0
    public FantasyTeam(int id, string name, string owner)
        : this(id, name, owner, 0, 0, 0, 0)
    {
    }

    //Full constructor - used when a team is loaded with an existing record
    //(the database code in Phase 2 will use this one)
    public FantasyTeam(int id, string name, string owner, int wins, int losses,
        int ties, double pointsFor)
    {
        TeamId = id;
        TeamName = name;
        OwnerName = owner;
        Wins = wins;
        Losses = losses;
        Ties = ties;
        PointsFor = pointsFor;
        _roster = new List<Player>();
    }

    //Adds a player and links the player back to this team
    public void AddPlayer(Player p)
    {
        if (!_roster.Contains(p))
        {
            _roster.Add(p);
        }
        p.FantasyTeamId = TeamId;
    }

    //Releases a player; returns false if the player is not on this roster
    public bool RemovePlayer(int playerId)
    {
        Player? p = _roster.Find(x => x.PlayerId == playerId);
        if (p == null)
        {
            return false;
        }
        _roster.Remove(p);
        p.FantasyTeamId = null;
        return true;
    }

    //IScorable: the team's score is the total of every rostered player
    public double GetTotalPoints(int week)
    {
        double total = 0;
        foreach (Player p in _roster)
        {
            total += p.GetTotalPoints(week);
        }
        return Math.Round(total, 2);
    }

    //IScorable: one line per player plus the team total
    public string GetScoreSummary(int week)
    {
        string rval = TeamName + " - Week " + week + "\n";
        foreach (Player p in _roster)
        {
            rval += "   " + p.GetScoreSummary(week) + "\n";
        }
        rval += string.Format("   {0,-27} {1,6:F2} pts\n", "TEAM TOTAL", GetTotalPoints(week));
        return rval;
    }

    //Adds a W, L or T to the record along with the points scored that week
    public void RecordResult(char result, double pointsScored)
    {
        switch (char.ToUpper(result))
        {
            case 'W': Wins++; break;
            case 'L': Losses++; break;
            case 'T': Ties++; break;
            default:
                throw new ArgumentException("Result must be W, L or T");
        }
        PointsFor = Math.Round(PointsFor + pointsScored, 2);
    }

    public override string ToString()
    {
        return TeamName + " (" + OwnerName + ") " + Wins + "-" + Losses + "-" + Ties;
    }
}
