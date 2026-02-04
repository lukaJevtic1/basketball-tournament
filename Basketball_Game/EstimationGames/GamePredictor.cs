using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstimationGames
{

    internal class GamePredictor
    {
        private const double homeCourtAdvantage = 1.05; // Prednost za FRA(zbog OLY u Francuskoj)
        private const double referee = 1.05; // Sudija daje prednost ekipama sa boljim Fiba rangom

        public static (int homeScore, int awayScore, int hasGivenUp) PredictScore(
            List<GameInfo> homeTeamGames,
            List<GameInfo> awayTeamGames,
            int homeTeamFibaRank,
            int awayTeamFibaRank,
            bool isTeamFRA)
        {
            Random rnd = new Random();
            int surrenderCheck = rnd.Next(1, 10000); // Povećan opseg da se smanji verovatnoća predaje

            if (surrenderCheck <= 5) return (80, 60, -1); // Predao protivnik
            if (surrenderCheck <= 10) return (60, 80, 1); // Predao home

            // Hometeam
            long homeTeamPointsScored = homeTeamGames.Sum(game => (long)game.Result.Item1);
            long homeTeamPointsConceded = homeTeamGames.Sum(game => (long)game.Result.Item2);

            // Awayteam
            long awayTeamPointsScored = awayTeamGames.Sum(game => (long)game.Result.Item1);
            long awayTeamPointsConceded = awayTeamGames.Sum(game => (long)game.Result.Item2);

            // Prosečan broj poena
            double homeTeamAvgPointsScored = homeTeamGames.Any() ? (double)homeTeamPointsScored / homeTeamGames.Count : 0;
            double homeTeamAvgPointsConceded = homeTeamGames.Any() ? (double)homeTeamPointsConceded / homeTeamGames.Count : 0;
            double awayTeamAvgPointsScored = awayTeamGames.Any() ? (double)awayTeamPointsScored / awayTeamGames.Count : 0;
            double awayTeamAvgPointsConceded = awayTeamGames.Any() ? (double)awayTeamPointsConceded / awayTeamGames.Count : 0;

            // Uzimanje u obzir FIBA rangiranja
            double fibaRankFactor = Math.Log((double)(homeTeamFibaRank + awayTeamFibaRank) / Math.Abs(homeTeamFibaRank - awayTeamFibaRank + 1));
            double homeTeamRankingFactor = 1 + (1.0 / (homeTeamFibaRank + 1)) * fibaRankFactor;
            double awayTeamRankingFactor = 1 + (1.0 / (awayTeamFibaRank + 1)) * fibaRankFactor;

            // Faktor domaćeg terena (samo za Francusku)
            double adjustedHomeCourtAdvantage = isTeamFRA ? 1.1 : 1.0;  // Povećana prednost za domaći teren
            double refereeBiasH = 1.0;
            double refereeBiasA = 1.0;

            if (homeTeamFibaRank < awayTeamFibaRank)
                refereeBiasH = 1.1;
            else
                refereeBiasA = 1.1;

            // Dodavanje nepredviđenih poena 
            int homeScoreModifier = GenerateRandomModifier(homeTeamFibaRank);
            int awayScoreModifier = GenerateRandomModifier(awayTeamFibaRank);

            // Predikcija rezultata
            int predictedHomeTeamScore = (int)((homeTeamAvgPointsScored * homeTeamRankingFactor * adjustedHomeCourtAdvantage + awayTeamAvgPointsConceded * awayTeamRankingFactor) * refereeBiasH / 2.3) + homeScoreModifier;
            int predictedAwayTeamScore = (int)((awayTeamAvgPointsScored * awayTeamRankingFactor + homeTeamAvgPointsConceded * homeTeamRankingFactor * adjustedHomeCourtAdvantage) * refereeBiasA / 2.3) + awayScoreModifier;

            // Ograničenje rezultata kako bi se izbegli preveliki brojevi
            predictedHomeTeamScore = Math.Max(predictedHomeTeamScore, 0);
            predictedAwayTeamScore = Math.Max(predictedAwayTeamScore, 0);

            return (predictedHomeTeamScore, predictedAwayTeamScore, 0);
        }

        private static int GenerateRandomModifier(int teamRank)
        {
            Random rnd = new Random();
            return rnd.Next(-5, 6); // Generiše broj između -5 i 5 (uključujući i 5)
        }

    }
}
