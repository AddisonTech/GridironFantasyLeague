# Gridiron Fantasy League Manager

SDC320 Advanced Object-Oriented Programming Using C#, ECPI University
Addison Smith (addsmi1720)

A C# console application for running a small fantasy football league from the terminal. The commissioner creates teams, rosters NFL players, enters weekly stats, and the application scores every player by position, decides each week's matchups, and keeps the standings.

## Run it

Requires the .NET 8 SDK. The first build restores the Microsoft.Data.Sqlite package from NuGet.

```
dotnet run
```

The league is saved in `league.db`, a SQLite file created next to the project the first time it runs. When the database is empty, answer `Y` to load a sample league (4 teams, 26 players, stats for weeks 1 and 2), then choose `6` and play week 1. Every change is saved as you make it, so the next run picks up where you left off. Delete `league.db` to start over.

## Project phases

| Phase | Week | Status |
|---|---|---|
| Phase 1: Class Implementation | 3 | Done (tag Phase1). All data kept in memory. |
| Phase 2: Database Implementation | 4 | Done (tag Phase2). LeagueDatabase and SQLite CRUD on all four tables. |
| Final Release | 5 | Summary and requirement mapping. |

## Classes

| File | Role |
|---|---|
| IScorable.cs | Interface: GetTotalPoints and GetScoreSummary, implemented by Player and FantasyTeam |
| Player.cs | Abstract base class with abstract CalculatePoints; holds the player's WeeklyStats (composition) |
| Quarterback.cs, RunningBack.cs, WideReceiver.cs, TightEnd.cs, Kicker.cs, Defense.cs | Position subclasses, each overriding CalculatePoints with its own scoring rules (polymorphism) |
| WeeklyStat.cs | One player's stat line for one week |
| FantasyTeam.cs | A team composed of its roster of Players; private roster with a read-only view |
| Matchup.cs | A head-to-head game between two teams for one week |
| League.cs | Composed of teams, matchups and the free-agent pool; standings, top scorers, scheduling |
| LeagueMenu.cs | All terminal input and output; saves every change through LeagueDatabase |
| LeagueDatabase.cs | All SQLite access: creates the tables, CRUD on every table, loads and saves the league |
| SampleData.cs | Loads the sample league (sample stat lines are made up for demonstration) |
| Program.cs | Entry point |

## Requirement coverage

| Requirement | Where |
|---|---|
| Terminal input and output | LeagueMenu |
| Interface | IScorable |
| Abstract class | Player |
| Composition | FantasyTeam has Players, League has FantasyTeams and Matchups, Player has WeeklyStats |
| Polymorphism | Six CalculatePoints overrides; PrintScoreboard ranks any IScorable (teams or players) |
| Constructors | Every class; position subclasses chain to the protected Player constructor; FantasyTeam overloads its constructor |
| Access specifiers | Private fields and setters, protected Player constructor and Stats list, private menu helpers |
| SQLite CRUD | LeagueDatabase: Create, Read, Update and Delete on Teams, Players, WeeklyStats and Matchups |

## Scoring

| Position | Rules |
|---|---|
| QB | 1 per 25 pass yds, 4 per pass TD, -2 per INT, 1 per 10 rush yds, 6 per rush TD, -2 per fumble lost |
| RB | 1 per 10 rush or rec yds, 6 per TD, 0.5 per reception, -2 per fumble lost |
| WR | 1 per reception, 1 per 10 rec or rush yds, 6 per TD, -2 per fumble lost |
| TE | 1.5 per reception, 1 per 10 rec yds, 6 per TD, -2 per fumble lost |
| K | 3 per FG 0-39, 4 per FG 40-49, 5 per FG 50+, 1 per XP, -1 per missed FG |
| DEF | 1 per sack, 2 per INT or fumble recovery, 6 per TD, points-allowed tier from 10 (shutout) to -4 (35+) |

## Database

| Table | Holds | Relationships |
|---|---|---|
| Teams | Team name, owner, wins, losses, ties, season points | One team has many players and many matchups |
| Players | Name, NFL team, position, fantasy team | Deleting a team makes its players free agents (ON DELETE SET NULL) |
| WeeklyStats | One stat line per player per week | Deleting a player deletes their stats (ON DELETE CASCADE) |
| Matchups | Week, home and away team, scores, completed flag | Deleting a team deletes its matchups (ON DELETE CASCADE) |

| Menu option | Database operation |
|---|---|
| 1 Add team, 2 Add player, 4 Enter stats, 6 Play week | Create |
| 3 Roster, 5 Breakdown, 7 Standings, 8 Top scorers, 11 Free agents, and loading at startup | Read |
| 4 Correct stats, 6 Play week, 9 Trade, sign or release, 14 Rename team | Update |
| 10 Delete team, 12 Delete player, 13 Delete a stat line | Delete |
