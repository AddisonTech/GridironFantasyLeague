/*******************************************************************
* Name: Addison Smith
* Date: 12/6/2026
* Assignment: SDC320 Course Project - Database Implementation (Phase 2)
*
* Abstract base class for every rostered player. It holds what all
* positions share (name, NFL team, fantasy team, weekly stats) and
* implements IScorable. The scoring math is left to each position
* through the abstract CalculatePoints method, which is the main
* demonstration of polymorphism in the application.
*
* Player is composed of its WeeklyStat objects. Create() is a factory
* that turns a position code into the right subclass.
*/
public abstract class Player : IScorable
{
    private int _playerId;

    public int PlayerId
    {
        get { return _playerId; }
    }

    public string Name { get; set; }
    public string NflTeam { get; set; }

    //Null means the player is a free agent
    public int? FantasyTeamId { get; set; }

    //Each position returns its own code (QB, RB, WR, TE, K, DEF)
    public abstract string Position { get; }

    //The stat names that apply to this position, used by the menu
    //to prompt only for stats that score for this player
    public abstract string[] RelevantStats { get; }

    //The player's weekly stat lines (composition)
    protected List<WeeklyStat> Stats { get; private set; }

    //Protected: only the position subclasses can call this constructor
    protected Player(int id, string name, string nflTeam, int? teamId)
    {
        _playerId = id;
        Name = name;
        NflTeam = nflTeam;
        FantasyTeamId = teamId;
        Stats = new List<WeeklyStat>();
    }

    //Adds a week's stat line, replacing any line already entered for that week
    public void AddStat(WeeklyStat stat)
    {
        Stats.RemoveAll(s => s.Week == stat.Week);
        Stats.Add(stat);
    }

    //Read-only view of every stat line, used when saving to the database
    public IReadOnlyList<WeeklyStat> StatLines
    {
        get { return Stats.AsReadOnly(); }
    }

    //Removes a week's stat line; returns false if there wasn't one
    public bool RemoveStat(int week)
    {
        return Stats.RemoveAll(s => s.Week == week) > 0;
    }

    //Returns the stat line for a week, or null if none was entered
    public WeeklyStat? GetStat(int week)
    {
        return Stats.Find(s => s.Week == week);
    }

    //Scores one stat line - every position must provide its own rules
    public abstract double CalculatePoints(WeeklyStat stat);

    //IScorable: the points for one week, rounded to 2 decimal places
    public double GetTotalPoints(int week)
    {
        WeeklyStat? stat = GetStat(week);
        if (stat == null)
        {
            return 0;
        }
        return Math.Round(CalculatePoints(stat), 2);
    }

    //IScorable: name, position, the week's stats, and the points
    public virtual string GetScoreSummary(int week)
    {
        WeeklyStat? stat = GetStat(week);
        string statText = stat == null ? "Wk " + week + ": no stats entered" : stat.ToString();
        return string.Format("{0,-22} {1,-4} {2,6:F2} pts   {3}",
            Name, Position, GetTotalPoints(week), statText);
    }

    public override string ToString()
    {
        return Name + " (" + Position + ", " + NflTeam + ")";
    }

    //Factory: builds the right subclass from a position code. The menu
    //uses it for new players, and LeagueDatabase uses it when rows come
    //back from the Players table.
    public static Player Create(string position, int id, string name,
        string nflTeam, int? teamId)
    {
        switch (position.ToUpper())
        {
            case "QB": return new Quarterback(id, name, nflTeam, teamId);
            case "RB": return new RunningBack(id, name, nflTeam, teamId);
            case "WR": return new WideReceiver(id, name, nflTeam, teamId);
            case "TE": return new TightEnd(id, name, nflTeam, teamId);
            case "K": return new Kicker(id, name, nflTeam, teamId);
            case "DEF": return new Defense(id, name, nflTeam, teamId);
            default:
                throw new ArgumentException("Unknown position: " + position);
        }
    }
}
