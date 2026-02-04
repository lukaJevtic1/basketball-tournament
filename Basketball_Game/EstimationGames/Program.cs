
using EstimationGames;
using System.Collections.Generic;
using EstimationGames;
using System.Text;
using System.Text.RegularExpressions;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Globalization;
using System.Runtime.CompilerServices;


DateTime startOlympicGames = new DateTime(2024, 7, 20);
DB database = DB.Instance;

var exibitionGames = database.GetExsibition(); // egzibicione utakmice Dictionary<string, List<GameInfo>>
var groups = database.GetGroups(); // grupe Dictionary<string, List<Team>
var historyOfGames = new GamesHistory(exibitionGames);
CalendarGames calendar = new CalendarGames(groups, startOlympicGames);
GroupTable[] table = new GroupTable[groups.Count];

//pravimo tabele(A,B,C)
int index = 0;
foreach (var group in groups)
{
    table[index++] = new GroupTable(group.Key, group.Value);
}

GameCalendar(calendar);
SimulateGroups(table,groups, startOlympicGames, calendar, historyOfGames, database);
ShowTable(table, database);


Console.ReadKey();
//Ko je prosao dalje top8 Code.
//List<TeamRanking> top8Team = GroupTable.RankAndFilterTeams(table);

/*List<(TeamRanking, TeamRanking)> quarterFinals;
List<(TeamRanking, TeamRanking)> semiFinals;

(semiFinals, quarterFinals) = Draw.GenerateDraw(top8Team, historyOfGames.gamesFromGroup);
Console.WriteLine("Parovi četvrtfinala:");
foreach (var match in quarterFinals)
{
    Console.WriteLine($"{match.Item1.IsoCode} vs {match.Item2.IsoCode}");
}*/


/*Console.WriteLine("");
var semifinals = SimulateQualification(quarterFinals, startOlympicGames, historyOfGames, database,"Cetvrtfinale");
var final = SimulateQualification(semifinals, startOlympicGames, historyOfGames, database, "Polufinale");
// finale
TeamRanking team1 = null, team2 = null;
foreach (var match in final)
{
     team1 = match.Item1;
     team2 = match.Item2;
}
//porazeni timovi
TeamRanking thirdPlaceTeam1 = null, thirdPlaceTeam2 = null;
foreach (var match in semifinals)
{
    if (!(team1 == match.Item1 || match.Item1 == team2))
    {
        //Console.WriteLine(match.Item1.IsoCode);
        thirdPlaceTeam1 = match.Item1;
    }
    else
    {
        Console.WriteLine(match.Item2.IsoCode);
        thirdPlaceTeam2 = match.Item2;
    }
}
var (thirdPlaceWinner, thirdPlaceLoser) = SimulateFinal(thirdPlaceTeam1, thirdPlaceTeam2, startOlympicGames, historyOfGames, database, "Utakmica za treće mesto");
var (winner, looser) = SimulateFinal(team1, team2, startOlympicGames, historyOfGames, database, "Finale");
Console.WriteLine("1. " + winner.IsoCode);
Console.WriteLine("2. " + looser.IsoCode);
Console.WriteLine("3. " + thirdPlaceWinner.IsoCode);
*/

static int giveMeindex(string group, GroupTable[] table)
{
    for (int i = 0; i < table.Length; i++)
    {
        if (table[i].Group.Equals(group))
            return i;
    }
    return 0;
}

static void GameCalendar(CalendarGames calendar)
{
    Console.WriteLine("****************Kalendar Takmicenja****************");
    foreach (var match in calendar.Matches)
    {

        Console.WriteLine(match.HomeTeam.TeamName + " - " + match.AwayTeam.TeamName + " datum - " + match.MatchDate.ToString("dd/MM/yyyy"));

    }
    Console.WriteLine("***************************************************");
}

static void SimulateGroups(
    GroupTable[] table,
    Dictionary<string, List<Team>> groups,
    DateTime startOlympicGames,
    CalendarGames calendar,
    GamesHistory historyOfGames,
    DB database)
{
    // Olimpijada počinje dan nakon 20-og
    startOlympicGames = startOlympicGames.AddDays(1);

    for (int round = 1; round < 7; round++)
    {
        Console.WriteLine($"\n{round} kolo\n");
        var matches = calendar.GetMatchesByDate(startOlympicGames);

        foreach (var match in matches)
        {
            Team home = match.HomeTeam;
            Team away = match.AwayTeam;
            string group = database.GetGroupForTeam(home.IsoCode);
            int groupIndex = giveMeindex(group, table);

            bool isFranceInvolved = home.IsoCode.Equals("FRA") || away.IsoCode.Equals("FRA");

            (int homeScore, int awayScore, int hasGivenUp) =
                GamePredictor.PredictScore(
                    historyOfGames.GetGames(home.IsoCode),
                    historyOfGames.GetGames(away.IsoCode),
                    home.FibaRanking,
                    away.FibaRanking,
                    isFranceInvolved);

            string score = $"{homeScore}-{awayScore}";
            Console.WriteLine($"Grupa: {group}");
            Console.WriteLine($"{home.TeamName} - {away.TeamName} ({score})");

            GameInfo homeGameInfo = new GameInfo(startOlympicGames.ToString("dd/MM/yy"), away.TeamName, score);
            table[groupIndex].SetPoints(home, homeGameInfo, away, hasGivenUp);

            historyOfGames.AddGame(home.IsoCode, homeGameInfo);
            historyOfGames.AddGameGroup(home.IsoCode, homeGameInfo);
            score = $"{awayScore}-{homeScore}";
            GameInfo awayGameInfo = new GameInfo(startOlympicGames.ToString("dd/MM/yy"), home.TeamName, score)
            {
                Result = new Tuple<int, int>(awayScore, homeScore),
                Opponent = home.IsoCode
            };
            historyOfGames.AddGame(away.IsoCode, awayGameInfo);
            historyOfGames.AddGameGroup(home.IsoCode, homeGameInfo);
        }

        startOlympicGames = startOlympicGames.AddDays(1);
    }
}

static void ShowTable(GroupTable[] table, DB database)
{
    // Sort tables by points in descending order
    for (int i = 0; i < table.Length; i++)
    {
        table[i].SortByPointsDescending();
    }

    Console.WriteLine("**************************");
    Console.WriteLine("Konačan plasman u grupama:");

    for (int i = 0; i < table.Length; i++)
    {
        Console.WriteLine($"Grupa {table[i].Group} (Ime - pobede / porazi / bodovi / postignuti koševi / primljeni koševi / koš razlika)");

        int groupPosition = 1;
        foreach (var team in table[i].TeamStats)
        {
            string teamName = database.GetNameByIsoCode(team.Key);
            int wins = team.Value.Wins;
            int losses = team.Value.Losses;
            int points = team.Value.Points;
            int pointsScored = team.Value.totalPointsScored;
            int pointsConceded = team.Value.totalPointsConceded;
            int goalDifference = pointsScored - pointsConceded;

            Console.WriteLine($"{groupPosition++}. {teamName}  {wins} / {losses} / {points} / {pointsScored} / {pointsConceded} / {goalDifference}");
        }
    }
}
static List<(TeamRanking, TeamRanking)> SimulateQualification(
    List<(TeamRanking, TeamRanking)> matches,
    DateTime startOlympicGames,
    GamesHistory historyOfGames,
    DB database,
    string nameOfPhase)
{
    Console.WriteLine(nameOfPhase);
    HashSet<TeamRanking> semiFinalists = new HashSet<TeamRanking>(); // Koristimo HashSet da izbegnemo duplikate

    foreach (var match in matches)
    {
        TeamRanking homeTeamRanking = match.Item1;
        TeamRanking awayTeamRanking = match.Item2;

        // Preuzimanje timova na osnovu ISO koda
        try
        {
            homeTeam = database.GetTeamByIsoCode(homeTeamRanking.IsoCode);
            awayTeam = database.GetTeamByIsoCode(awayTeamRanking.IsoCode);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Greška pri učitavanju tima: {ex.Message}");
            return matches; // ili continue
        }

        // Predviđanje rezultata utakmice
        bool isFranceInvolved = homeTeam.IsoCode.Equals("FRA") || awayTeam.IsoCode.Equals("FRA");

        (int homeScore, int awayScore, int hasGivenUp) =
            GamePredictor.PredictScore(
                historyOfGames.GetGames(homeTeam.IsoCode),
                historyOfGames.GetGames(awayTeam.IsoCode),
                homeTeam.FibaRanking,
                awayTeam.FibaRanking,
                isFranceInvolved);

        string score = $"{homeScore}-{awayScore}";
        Console.WriteLine($"{homeTeam.TeamName} vs {awayTeam.TeamName} ({score})");

        // Dodavanje igre u istoriju igara
      
       
   
        GameInfo homeGameInfo = new GameInfo(startOlympicGames.ToString("dd/MM/yy"), homeTeam.TeamName, homeScore, awayScore);
        historyOfGames.AddGame(homeTeam.IsoCode, homeGameInfo);

        GameInfo awayGameInfo = new GameInfo(startOlympicGames.ToString("dd/MM/yy"), awayTeam.TeamName, homeScore, awayScore)
        {
            Result = new Tuple<int, int>(awayScore, homeScore),
            Opponent = homeTeam.IsoCode
        };
        historyOfGames.AddGame(awayTeam.IsoCode, awayGameInfo);

        // Odredi pobednika
        TeamRanking winner = homeScore > awayScore ? homeTeamRanking : awayTeamRanking;

        // Dodaj pobednika u HashSet da se izbegnu duplikati
        semiFinalists.Add(winner);
    }

     //Proveri da li imamo dovoljno timova za formiranje parova
    if (semiFinalists.Count % 2 != 0)
    {
        throw new InvalidOperationException("Broj timova za polufinale nije ispravan.");
    }

    // Formiraj parove za polufinale
    List<(TeamRanking, TeamRanking)> semiFinalPairs = new List<(TeamRanking, TeamRanking)>();
    var semiFinalistsList = semiFinalists.ToList(); // Pretvaranje HashSet-a u listu
    for (int i = 0; i < semiFinalistsList.Count; i += 2)
    {
        semiFinalPairs.Add((semiFinalistsList[i], semiFinalistsList[i + 1]));
    }

    Console.WriteLine(" ");
    return semiFinalPairs;
}
/*static (TeamRanking, TeamRanking) SimulateFinal(
    TeamRanking team1Ranking,
    TeamRanking team2Ranking,
    DateTime matchDate,
    GamesHistory historyOfGames,
    DB database,
    string matchName)
{
    Console.WriteLine(matchName);

    // Preuzimanje timova na osnovu ISO koda
    try
    {
        Team team1 = database.GetTeamByIsoCode(team1Ranking.IsoCode);
        Team team2 = database.GetTeamByIsoCode(team2Ranking.IsoCode);

        if (team1 == null || team2 == null)
            throw new Exception("Tim nije pronađen.");
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
    }

    // Predviđanje rezultata utakmice
    bool isFranceInvolved = team1.IsoCode.Equals("FRA") || team2.IsoCode.Equals("FRA");

    (int team1Score, int team2Score, int hasGivenUp) =
        GamePredictor.PredictScore(
            historyOfGames.GetGames(team1.IsoCode),
            historyOfGames.GetGames(team2.IsoCode),
            team1.FibaRanking,
            team2.FibaRanking,
            isFranceInvolved);

    string score = $"{team1Score}-{team2Score}";
    Console.WriteLine($"{team1.TeamName} vs {team2.TeamName} ({score})");

    // Dodavanje igre u istoriju igara
    GameInfo team1GameInfo = new GameInfo(matchDate.ToString("dd/MM/yy"), team2.TeamName, team1Score, team2Score);
    historyOfGames.AddGame(team1.IsoCode, team1GameInfo);

    GameInfo team2GameInfo = new GameInfo(matchDate.ToString("dd/MM/yy"), team1.TeamName, team2Score, team1Score)
    {
        Result = new Tuple<int, int>(team2Score, team1Score),
        Opponent = team1.IsoCode
    };
    historyOfGames.AddGame(team2.IsoCode, team2GameInfo);

    // Odredi pobednika
    TeamRanking winner = team1Score > team2Score ? team1Ranking : team2Ranking;

    // Poraženi
    TeamRanking loser = team1Score > team2Score ? team2Ranking : team1Ranking;

    // Vraća se par pobednika i poraženog
    return (winner, loser);
}*/