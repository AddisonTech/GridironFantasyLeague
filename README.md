# Gridiron Fantasy League Manager

A C# console application for running a small fantasy football league from the terminal. The commissioner creates teams, rosters NFL players and enters weekly stats. The application scores every player by position, decides each week's matchups, keeps the standings, and saves everything in a SQLite database.

Built by Addison Smith for SDC320 Advanced Object-Oriented Programming Using C# at ECPI University.

## Video Demo

[Watch the demo on YouTube](https://youtu.be/aiOsldI4kRU)

## Run It

Requires the .NET 8 SDK. The first build restores the Microsoft.Data.Sqlite package from NuGet.

```
dotnet run
```

The league is saved in `league.db`, a SQLite file created next to the project the first time it runs. When the database is empty, answer `Y` to load a sample league (4 teams, 26 players, stats for weeks 1 and 2), then choose `6` and play week 1. Every change is saved as you make it, so the next run picks up where you left off. Delete `league.db` to start over.

## Folder Structure

```
GridironFantasyLeague/
  Program.cs                     Entry point: opens the database, loads the league, starts the menu
  GridironFantasyLeague.csproj
  Models/                        The league itself
    IScorable.cs                 Interface: GetTotalPoints and GetScoreSummary
    Player.cs                    Abstract base class for every position
    Quarterback.cs  RunningBack.cs  WideReceiver.cs
    TightEnd.cs  Kicker.cs  Defense.cs    One class per position, each with its own scoring
    WeeklyStat.cs                One player's stat line for one week
    FantasyTeam.cs               A team and its roster
    Matchup.cs                   A head to head game for one week
    League.cs                    Teams, matchups, free agents, scheduling
  Data/                          Storage
    LeagueDatabase.cs            All SQLite access and CRUD
    SampleData.cs                Sample league for demos
  UI/
    LeagueMenu.cs                All terminal input and output
  docs/                          Proposal and design, project summary, diagrams
```

## Sample Session

A first run: load the sample league, add a team, rename it, delete it, play week 1 and view the standings.

```
Addison Smith - Gridiron Fantasy League Manager
Final Release: fantasy football league manager with SQLite storage

The database is empty. Load the sample league? (Y/N): Y
Sample league saved to league.db: 4 teams, 26 players, stats for weeks 1 and 2.

==============================================
  Gridiron Fantasy League  (saved in league.db)
==============================================
  1. Add team
  2. Add player
  3. View roster
  4. Enter or correct weekly stats
  5. Player point breakdown
  6. Play week
  7. Standings
  8. Top scorers by position
  9. Trade, sign or release player
 10. Delete team
 11. View free agents
 12. Delete player from league
 13. Delete a weekly stat line
 14. Rename team or change owner
  0. Exit
Choose an option: 1

Team name: Clemson Tigers
Owner name: Sam Carter
Added Clemson Tigers (Sam Carter) 0-0-0.

Choose an option: 14

   1. Honea Path Hornets (Addison Smith) 0-0-0
   2. Upstate Outlaws (Jordan Reed) 0-0-0
   3. Palmetto Punishers (Casey Moore) 0-0-0
   4. Anderson Avalanche (Taylor Brooks) 0-0-0
   5. Clemson Tigers (Sam Carter) 0-0-0
Edit which team? 5
New team name [Clemson Tigers]: Belton Bulldogs
New owner [Sam Carter]: 
Saved: Belton Bulldogs (Sam Carter) 0-0-0.

Choose an option: 10

   1. Honea Path Hornets (Addison Smith) 0-0-0
   2. Upstate Outlaws (Jordan Reed) 0-0-0
   3. Palmetto Punishers (Casey Moore) 0-0-0
   4. Anderson Avalanche (Taylor Brooks) 0-0-0
   5. Belton Bulldogs (Sam Carter) 0-0-0
Delete which team? 5
Type YES to delete Belton Bulldogs: YES
Belton Bulldogs was deleted. Its players are now free agents.

Choose an option: 6

Week to play (1-18): 1

----- Week 1 Results -----
Wk 1: Honea Path Hornets 89.60 vs Anderson Avalanche 81.14, winner Honea Path Hornets
Wk 1: Upstate Outlaws 82.76 vs Palmetto Punishers 88.98, winner Palmetto Punishers

----- Week 1 Team Scores -----
 1. Honea Path Hornets (Addison Smith) 1-0-0   89.60
 2. Palmetto Punishers (Casey Moore) 1-0-0     88.98
 3. Upstate Outlaws (Jordan Reed) 0-1-0        82.76
 4. Anderson Avalanche (Taylor Brooks) 0-1-0   81.14

----- Week 1 Top 5 Players -----
 1. Jalen Hurts (QB, PHI)                      27.28
 2. Josh Allen (QB, BUF)                       26.40
 3. Jahmyr Gibbs (RB, DET)                     23.30
 4. Puka Nacua (WR, LAR)                       23.20
 5. Bijan Robinson (RB, ATL)                   20.20

Choose an option: 7

----- Gridiron Fantasy League Standings -----
Rank Team                     Owner               W-L-T     Points
1    Honea Path Hornets       Addison Smith       1-0-0      89.60
2    Palmetto Punishers       Casey Moore         1-0-0      88.98
3    Upstate Outlaws          Jordan Reed         0-1-0      82.76
4    Anderson Avalanche       Taylor Brooks       0-1-0      81.14

Choose an option: 0

Goodbye. Your league is saved in league.db.
```

## Classes

| File | Role |
|---|---|
| Models/IScorable.cs | Interface: GetTotalPoints and GetScoreSummary, implemented by Player and FantasyTeam |
| Models/Player.cs | Abstract base class with abstract CalculatePoints; holds the player's WeeklyStats (composition) |
| Models/Quarterback.cs, RunningBack.cs, WideReceiver.cs, TightEnd.cs, Kicker.cs, Defense.cs | Position subclasses, each overriding CalculatePoints with its own scoring rules (polymorphism) |
| Models/WeeklyStat.cs | One player's stat line for one week |
| Models/FantasyTeam.cs | A team composed of its roster of Players; private roster with a read only view |
| Models/Matchup.cs | A head to head game between two teams for one week |
| Models/League.cs | Composed of teams, matchups and the free agent pool; standings, top scorers, scheduling |
| UI/LeagueMenu.cs | All terminal input and output; saves every change through LeagueDatabase |
| Data/LeagueDatabase.cs | All SQLite access: creates the tables, CRUD on every table, loads and saves the league |
| Data/SampleData.cs | Loads the sample league (sample stat lines are made up for demonstration) |
| Program.cs | Entry point |

![Class diagram](docs/images/class-diagram.png)

## Requirement Coverage

| Requirement | Where |
|---|---|
| Terminal input and output | UI/LeagueMenu.cs |
| Interface | Models/IScorable.cs |
| Abstract class | Models/Player.cs |
| Composition | FantasyTeam has Players, League has FantasyTeams and Matchups, Player has WeeklyStats |
| Polymorphism | Six CalculatePoints overrides; PrintScoreboard ranks any IScorable (teams or players) |
| Constructors | Every class; position subclasses chain to the protected Player constructor; FantasyTeam and Matchup overload their constructors |
| Access specifiers | Private fields and setters, protected Player constructor and Stats list, private menu helpers |
| SQLite CRUD | Data/LeagueDatabase.cs: Create, Read, Update and Delete on Teams, Players, WeeklyStats and Matchups |

The full requirements to design to implementation mapping is in `docs/Smith_Project_Summary.docx`.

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

![Database diagram](docs/images/database-diagram.png)

## Project Phases

| Phase | Week | Tag |
|---|---|---|
| Phase 1: Class Implementation | 3 | Phase1 |
| Phase 2: Database Implementation | 4 | Phase2 |
| Phase 3: Final Submission | 5 | Phase3 |

## Project Summary

### Project Name: Gridiron Fantasy League Manager

### Project Description
Gridiron Fantasy League Manager is a C# console application that runs a small fantasy football league for a family or office group that would otherwise keep score by hand. The commissioner adds teams and players and types in each week's stats, and the application does the rest: it scores every player with the rules for their position, totals each team, decides each matchup, and keeps the standings. All data is stored in SQLite, so the league carries over from one session to the next.

### Project Tasks
- **Task 1: Proposal (Week 1)**
  - Picked a realistic problem: small leagues scoring fantasy football by hand
  - Planned the features, output and data the application would need
- **Task 2: Design (Week 2)**
  - Designed the classes: IScorable interface, abstract Player, six position subclasses, FantasyTeam, League, Matchup, WeeklyStat, LeagueMenu and LeagueDatabase
  - Designed the four SQLite tables and their relationships
- **Task 3: Class implementation (Week 3, tag Phase1)**
  - Built every class with constructors, access specifiers, composition and polymorphic scoring
  - Built the terminal menu and a sample league, with all data kept in memory
- **Task 4: Database implementation (Week 4, tag Phase2)**
  - Added LeagueDatabase with Create, Read, Update and Delete on all four tables using parameterized SQL and transactions
  - Saved every change as it is made and loaded the league at startup
- **Task 5: Final submission (Week 5, tag Phase3)**
  - Organized the source into Models, Data and UI folders
  - Wrote the project summary with the requirements to design to implementation mapping, and recorded a video demonstration

### Project Skills Learned
- Object oriented design in C#: interfaces, abstract classes, inheritance, composition and polymorphism
- Constructor chaining and overloading, and choosing the right access specifier for each member
- SQLite with Microsoft.Data.Sqlite: schema design, foreign keys, parameterized queries, upserts and transactions
- Keeping in memory objects and a database in sync
- Building and validating a terminal user interface
- Git and GitHub: commits, tags and releases for each phase

### Language Used
- **C# (.NET 8)**: strong typing and full support for interfaces, abstract classes and polymorphism made it a natural fit for position based scoring
- **SQLite**: a single file database that needs no server, so the league travels with the project

### Development Process Used
- **Iterative, phase by phase**: proposal, design, class implementation, database implementation and final release, with each phase tagged in GitHub and feedback from one phase carried into the next

### Notes
- Requires the .NET 8 SDK. The first build restores this dependency from NuGet:
  - Microsoft.Data.Sqlite 8.0.11
- Run with `dotnet run` from the project folder.
- Delete `league.db` to start over with an empty league.

### Link to Project
[Gridiron Fantasy League Manager Repository](https://github.com/AddisonTech/GridironFantasyLeague)
