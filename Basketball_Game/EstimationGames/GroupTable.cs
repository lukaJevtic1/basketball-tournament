using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace EstimationGames
{

    internal class GroupTable
    {
        private string group;
        private Dictionary<string, TeamStats> teamStats; // Ključ je ISO kod tima

        public GroupTable(string group, List<Team> teams)
        {
            this.Group = group;
            this.TeamStats = new Dictionary<string, TeamStats>();

            foreach (var team in teams)
            {
                // Inicijalizacija statistike za svaki tim
                TeamStats[team.IsoCode] = new TeamStats();
            }
        }

        public string Group { get => group; set => group = value; }
        internal Dictionary<string, TeamStats> TeamStats { get => teamStats; set => teamStats = value; }


        public void SetPoints(Team team, GameInfo gameInfo, Team opponent, int hasGivenUp)
        {
            if (!TeamStats.ContainsKey(team.IsoCode) || !TeamStats.ContainsKey(opponent.IsoCode))
                return; // Ako timovi nisu pronađeni, izlazimo iz metode

            var teamStat = TeamStats[team.IsoCode];
            var opponentStat = TeamStats[opponent.IsoCode];



            if (hasGivenUp == 1)
            {
                // Home team has given up
                opponentStat.Points += 2; // Opponent (guest) gets 2 points
                opponentStat.Wins++;
                teamStat.Losses++;
            }
            else if (hasGivenUp == -1)
            {
                // Away team has given up
                teamStat.Points += 2; // Home team gets 2 points
                teamStat.Wins++;
                opponentStat.Losses++;
            }
            else
            {
                // Game result (no team has given up)
                int teamScore = gameInfo.Result.Item1;
                int opponentScore = gameInfo.Result.Item2;

                if (teamScore > opponentScore)
                {
                    // Team won
                    teamStat.Points += 2; // Team gets 2 points
                    teamStat.Wins++;
                    opponentStat.Losses++;
                }
                else if (teamScore < opponentScore)
                {
                    // Team lost
                    teamStat.Points += 1; // Team gets 1 point
                    teamStat.Losses++;
                    opponentStat.Points += 2; // Opponent gets 2 points
                    opponentStat.Wins++;
                }
                else
                {
                    // Draw
                    teamStat.Points += 1; // Team gets 1 point
                    opponentStat.Points += 1; // Opponent gets 1 point
                }
                // Dodajemo informacije o igri za oba tima
                //Domacin
                teamStat.Games.Add(gameInfo);
                teamStat.totalPointsScored += gameInfo.Result.Item1;
                teamStat.totalPointsConceded += gameInfo.Result.Item2;
                // obrnuto za protivnika
                var (res1, res2) = gameInfo.Result;
                gameInfo.Opponent = team.IsoCode;
                gameInfo.Result = new Tuple<int, int>(res2, res1);
                opponentStat.Games.Add(gameInfo);
                opponentStat.totalPointsScored += gameInfo.Result.Item1;
                opponentStat.totalPointsConceded += gameInfo.Result.Item2;
            }
        }

        public void SortByPointsDescending()
        {
            var sortedTeams = TeamStats.OrderByDescending(ts => ts.Value.Points)
                                       .ThenByDescending(ts => ts.Value.Wins)
                                       .ThenByDescending(ts => GetHeadToHeadResult(ts.Key))
                                       .ThenByDescending(ts => GetPointDifferenceInRound(ts.Key))
                                       .ToList();

            // Create a new sorted dictionary
            var sortedTeamStats = new Dictionary<string, TeamStats>();

            foreach (var team in sortedTeams)
            {
                sortedTeamStats[team.Key] = team.Value;
            }

            // Replace the original dictionary with the sorted one
            TeamStats = sortedTeamStats;

            // Optional: Print the results after sorting
            // foreach (var team in TeamStats)
            //{
            //    Console.WriteLine($"Team: {team.Key}, Points: {team.Value.Points}, Wins: {team.Value.Wins}, Losses: {team.Value.Losses}");
            //}
        }
        private int GetHeadToHeadResult(string isoCode)
        {
            var teamStat = TeamStats[isoCode];
            int totalPoints = 0;

            foreach (var game in teamStat.Games)
            {
                string opponentIsoCode = game.Opponent;

                if (TeamStats.ContainsKey(opponentIsoCode))
                {
                    var opponentGame = TeamStats[opponentIsoCode].Games.FirstOrDefault(g => g.Opponent == isoCode);
                    if (opponentGame != null)
                    {
                        int teamScore = game.Result.Item1;
                        int opponentScore = opponentGame.Result.Item2;

                        if (teamScore > opponentScore)
                        {
                            totalPoints += 2; // Tim je pobedio
                        }
                        else if (teamScore < opponentScore)
                        {
                            totalPoints += 0; // Tim je izgubio
                        }
                        else
                        {
                            totalPoints += 1; // Nerešeno
                        }
                    }
                }
            }

            return totalPoints;
        }

        private int GetPointDifferenceInRound(string isoCode)
        {
            var teamStat = TeamStats[isoCode];
            int totalPointDifference = 0;

            foreach (var game in teamStat.Games)
            {
                string opponentIsoCode = game.Opponent;

                if (TeamStats.ContainsKey(opponentIsoCode))
                {
                    var opponentGame = TeamStats[opponentIsoCode].Games.FirstOrDefault(g => g.Opponent == isoCode);
                    if (opponentGame != null)
                    {
                        int teamScore = game.Result.Item1;
                        int opponentScore = opponentGame.Result.Item2;

                        totalPointDifference += (teamScore - opponentScore);
                    }
                }
            }

            return totalPointDifference;
        }


        public List<TeamRanking> GetRankedTeams()
        {
            var rankedTeams = TeamStats.Select(ts => new TeamRanking
            {
                IsoCode = ts.Key,
                Points = ts.Value.Points,
                GoalDifference = ts.Value.totalPointsScored - ts.Value.totalPointsConceded,
                PointsScored = ts.Value.totalPointsScored
            })
            .OrderByDescending(t => t.Points)
            .ThenByDescending(t => t.GoalDifference)
            .ThenByDescending(t => t.PointsScored)
            .ToList();

            return rankedTeams;
        }



        public static List<TeamRanking> RankAndFilterTeams(GroupTable[] tables)
        {
            var topTeams = new List<TeamRanking>();

            // Collect top 3 teams from each group
            foreach (var table in tables)
            {
                var rankedTeams = table.GetRankedTeams();
                topTeams.AddRange(rankedTeams.Take(3)); // Get top 3 teams from each group
            }

            // Rank top teams from all groups A, B, C
            var finalRankings = topTeams
                .OrderByDescending(t => t.Points)
                .ThenByDescending(t => t.GoalDifference)
                .ThenByDescending(t => t.PointsScored)
                .ToList();

            // Assign ranks from 1 to 9
            for (int i = 0; i < finalRankings.Count; i++)
            {
                finalRankings[i].Rank = i + 1;
            }

            // Get the list of top 8 teams based on ranking
            var top8Teams = finalRankings
                .Where(t => t.Rank <= 8)
                .ToList();

            // Optionally print the results
            Console.WriteLine("Timovi koji prolaze u eliminacionu fazu:");
           foreach (var team in top8Teams)
            {
                Console.WriteLine($"ISO kod: {team.IsoCode}, Rang: {team.Rank}, Bodovi: {team.Points}, Koš razlika: {team.GoalDifference}, Postignuti koševi: {team.PointsScored}");
            }

            return top8Teams;
        }



    }
}