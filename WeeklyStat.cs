/*******************************************************************
* Name: Addison Smith
* Date: 12/6/2026
* Assignment: SDC320 Course Project - Database Implementation (Phase 2)
*
* Holds one player's raw stat line for one week. Every stat any
* position could use is stored here; stats that do not apply to a
* position stay at zero. Set() lets the menu fill in a stat by name,
* and ToString() prints only the stats that are not zero.
*/
public class WeeklyStat
{
    public int StatId { get; set; }
    public int PlayerId { get; private set; }
    public int Week { get; private set; }

    //Passing
    public int PassYards { get; set; }
    public int PassTDs { get; set; }
    public int Interceptions { get; set; }

    //Rushing
    public int RushYards { get; set; }
    public int RushTDs { get; set; }

    //Receiving
    public int Receptions { get; set; }
    public int RecYards { get; set; }
    public int RecTDs { get; set; }

    //Offensive turnovers
    public int FumblesLost { get; set; }

    //Kicking
    public int Fg0To39 { get; set; }
    public int Fg40To49 { get; set; }
    public int Fg50Plus { get; set; }
    public int FgMissed { get; set; }
    public int XpMade { get; set; }

    //Team defense
    public int Sacks { get; set; }
    public int DefInterceptions { get; set; }
    public int FumbleRecoveries { get; set; }
    public int DefTDs { get; set; }
    public int PointsAllowed { get; set; }

    //Every stat column, in the order the WeeklyStats table stores them.
    //LeagueDatabase uses this list to build its SQL so the class and the
    //table can't drift apart.
    public static readonly string[] StatFields =
    {
        "PassYards", "PassTDs", "Interceptions", "RushYards", "RushTDs",
        "Receptions", "RecYards", "RecTDs", "FumblesLost",
        "Fg0To39", "Fg40To49", "Fg50Plus", "FgMissed", "XpMade",
        "Sacks", "DefInterceptions", "FumbleRecoveries", "DefTDs", "PointsAllowed"
    };

    //Creates a zeroed stat line for a player and week
    public WeeklyStat(int playerId, int week)
    {
        PlayerId = playerId;
        Week = week;
    }

    //Sets one stat by its property name; returns false if the name is unknown
    public bool Set(string field, int value)
    {
        switch (field)
        {
            case nameof(PassYards): PassYards = value; break;
            case nameof(PassTDs): PassTDs = value; break;
            case nameof(Interceptions): Interceptions = value; break;
            case nameof(RushYards): RushYards = value; break;
            case nameof(RushTDs): RushTDs = value; break;
            case nameof(Receptions): Receptions = value; break;
            case nameof(RecYards): RecYards = value; break;
            case nameof(RecTDs): RecTDs = value; break;
            case nameof(FumblesLost): FumblesLost = value; break;
            case nameof(Fg0To39): Fg0To39 = value; break;
            case nameof(Fg40To49): Fg40To49 = value; break;
            case nameof(Fg50Plus): Fg50Plus = value; break;
            case nameof(FgMissed): FgMissed = value; break;
            case nameof(XpMade): XpMade = value; break;
            case nameof(Sacks): Sacks = value; break;
            case nameof(DefInterceptions): DefInterceptions = value; break;
            case nameof(FumbleRecoveries): FumbleRecoveries = value; break;
            case nameof(DefTDs): DefTDs = value; break;
            case nameof(PointsAllowed): PointsAllowed = value; break;
            default: return false;
        }
        return true;
    }

    //Returns one stat by its property name
    public int Get(string field)
    {
        switch (field)
        {
            case nameof(PassYards): return PassYards;
            case nameof(PassTDs): return PassTDs;
            case nameof(Interceptions): return Interceptions;
            case nameof(RushYards): return RushYards;
            case nameof(RushTDs): return RushTDs;
            case nameof(Receptions): return Receptions;
            case nameof(RecYards): return RecYards;
            case nameof(RecTDs): return RecTDs;
            case nameof(FumblesLost): return FumblesLost;
            case nameof(Fg0To39): return Fg0To39;
            case nameof(Fg40To49): return Fg40To49;
            case nameof(Fg50Plus): return Fg50Plus;
            case nameof(FgMissed): return FgMissed;
            case nameof(XpMade): return XpMade;
            case nameof(Sacks): return Sacks;
            case nameof(DefInterceptions): return DefInterceptions;
            case nameof(FumbleRecoveries): return FumbleRecoveries;
            case nameof(DefTDs): return DefTDs;
            case nameof(PointsAllowed): return PointsAllowed;
            default:
                throw new ArgumentException("Unknown stat: " + field);
        }
    }

    //Prints only the stats that are not zero, e.g. "Wk 1: 287 pass yds, 2 pass TD"
    public override string ToString()
    {
        List<string> parts = new List<string>();
        AddPart(parts, PassYards, "pass yds");
        AddPart(parts, PassTDs, "pass TD");
        AddPart(parts, Interceptions, "INT thrown");
        AddPart(parts, RushYards, "rush yds");
        AddPart(parts, RushTDs, "rush TD");
        AddPart(parts, Receptions, "rec");
        AddPart(parts, RecYards, "rec yds");
        AddPart(parts, RecTDs, "rec TD");
        AddPart(parts, FumblesLost, "fumbles lost");
        AddPart(parts, Fg0To39, "FG 0-39");
        AddPart(parts, Fg40To49, "FG 40-49");
        AddPart(parts, Fg50Plus, "FG 50+");
        AddPart(parts, FgMissed, "FG missed");
        AddPart(parts, XpMade, "XP");
        AddPart(parts, Sacks, "sacks");
        AddPart(parts, DefInterceptions, "INT");
        AddPart(parts, FumbleRecoveries, "fumble rec");
        AddPart(parts, DefTDs, "def TD");

        //Points allowed means something even at zero (a shutout), so a
        //defense line always shows it once any defensive stat is entered
        if (Sacks + DefInterceptions + FumbleRecoveries + DefTDs + PointsAllowed > 0
            || parts.Count == 0)
        {
            parts.Add(PointsAllowed + " pts allowed");
        }

        return "Wk " + Week + ": " + string.Join(", ", parts);
    }

    //Helper used only by ToString
    private static void AddPart(List<string> parts, int value, string label)
    {
        if (value != 0)
        {
            parts.Add(value + " " + label);
        }
    }
}
