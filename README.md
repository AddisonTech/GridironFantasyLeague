# Gridiron Fantasy League Manager

SDC320 Advanced Object-Oriented Programming Using C#, ECPI University
Addison Smith (addsmi1720)

A C# console application for running a small fantasy football league from the terminal. The commissioner creates teams, rosters NFL players, enters weekly stats, and the application scores every player by position, decides each week's matchups, and keeps the standings.

## Run it

Requires the .NET 8 SDK.

```
dotnet run
```

Answer `Y` at the first prompt to load a sample league (4 teams, 26 players, stats for weeks 1 and 2), then choose `6` and play week 1.

## Project phases

| Phase | Week | Status |
|---|---|---|
| Phase 1: Class Implementation | 3 | Done (this tag). All data is kept in memory. |
| Phase 2: Database Implementation | 4 | Adds LeagueDatabase and SQLite CRUD. |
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
| LeagueMenu.cs | All terminal input and output |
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
| SQLite CRUD | Phase 2 |

## Scoring

| Position | Rules |
|---|---|
| QB | 1 per 25 pass yds, 4 per pass TD, -2 per INT, 1 per 10 rush yds, 6 per rush TD, -2 per fumble lost |
| RB | 1 per 10 rush or rec yds, 6 per TD, 0.5 per reception, -2 per fumble lost |
| WR | 1 per reception, 1 per 10 rec or rush yds, 6 per TD, -2 per fumble lost |
| TE | 1.5 per reception, 1 per 10 rec yds, 6 per TD, -2 per fumble lost |
| K | 3 per FG 0-39, 4 per FG 40-49, 5 per FG 50+, 1 per XP, -1 per missed FG |
| DEF | 1 per sack, 2 per INT or fumble recovery, 6 per TD, points-allowed tier from 10 (shutout) to -4 (35+) |
