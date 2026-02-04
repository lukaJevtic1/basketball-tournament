using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstimationGames
{
    internal class Draw
    {
       
            public static (List<(TeamRanking, TeamRanking)> quarterFinals, List<(TeamRanking, TeamRanking)> semiFinals) GenerateDraw(
                List<TeamRanking> topTeams,
                Dictionary<string, List<GameInfo>> groupStageGames)
            {
                // Define pots based on team ranks
                var potD = topTeams.Where(t => t.Rank == 1 || t.Rank == 2).ToList();
                var potE = topTeams.Where(t => t.Rank == 3 || t.Rank == 4).ToList();
                var potF = topTeams.Where(t => t.Rank == 5 || t.Rank == 6).ToList();
                var potG = topTeams.Where(t => t.Rank == 7 || t.Rank == 8).ToList();

                // Ensure that there are no previous matchups in quarter-finals
                var (potD_G_matches, potE_F_matches) = CreateQuarterFinals(potD, potG, potE, potF, groupStageGames);

                // Generate semi-final matchups
                var semiFinals = CreateSemiFinals(potD_G_matches, potE_F_matches);

                return (potD_G_matches, semiFinals);
            }

            private static (List<(TeamRanking, TeamRanking)> potD_G_matches, List<(TeamRanking, TeamRanking)> potE_F_matches) CreateQuarterFinals(
                List<TeamRanking> potD, List<TeamRanking> potG, List<TeamRanking> potE, List<TeamRanking> potF, Dictionary<string, List<GameInfo>> groupStageGames)
            {
                var rand = new Random();

                // Ensure no teams from the same group face each other
                var potD_G_matches = new List<(TeamRanking, TeamRanking)>();
                var potE_F_matches = new List<(TeamRanking, TeamRanking)>();

                // Pair Pot D with Pot G
                while (potD.Any() && potG.Any())
                {
                    var teamD = potD[rand.Next(potD.Count)];
                    var teamG = potG.FirstOrDefault(t => !HasPlayedAgainst(teamD, t, groupStageGames));
                    if (teamG != null)
                    {
                        potD.Remove(teamD);
                        potG.Remove(teamG);
                        potD_G_matches.Add((teamD, teamG));
                    }
                }

                // Pair Pot E with Pot F
                while (potE.Any() && potF.Any())
                {
                    var teamE = potE[rand.Next(potE.Count)];
                    var teamF = potF.FirstOrDefault(t => !HasPlayedAgainst(teamE, t, groupStageGames));
                    if (teamF != null)
                    {
                        potE.Remove(teamE);
                        potF.Remove(teamF);
                        potE_F_matches.Add((teamE, teamF));
                    }
                }

                return (potD_G_matches, potE_F_matches);
            }

            private static bool HasPlayedAgainst(TeamRanking team1, TeamRanking team2, Dictionary<string, List<GameInfo>> groupStageGames)
            {
                return groupStageGames.TryGetValue(team1.IsoCode, out var games)
                    && games.Any(game => game.Opponent == team2.IsoCode);
            }

            private static List<(TeamRanking, TeamRanking)> CreateSemiFinals(
                List<(TeamRanking, TeamRanking)> potD_G_matches, List<(TeamRanking, TeamRanking)> potE_F_matches)
            {
                var semiFinals = new List<(TeamRanking, TeamRanking)>();

                // Extract winners of Pot D & G and Pot E & F matches
                var winnersD_G = potD_G_matches.SelectMany(m => new[] { m.Item1, m.Item2 }).ToList();
                var winnersE_F = potE_F_matches.SelectMany(m => new[] { m.Item1, m.Item2 }).ToList();

                var rand = new Random();

                // Pair winners from Pot D & G with winners from Pot E & F
                while (winnersD_G.Any() && winnersE_F.Any())
                {
                    var teamD_G = winnersD_G[rand.Next(winnersD_G.Count)];
                    var teamE_F = winnersE_F.FirstOrDefault();
                    if (teamE_F != null)
                    {
                        winnersD_G.Remove(teamD_G);
                        winnersE_F.Remove(teamE_F);
                        semiFinals.Add((teamD_G, teamE_F));
                    }
                }

                return semiFinals;
            }
        }
}

