using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace EstimationGames
{
    internal class TeamStats
    {
        public int Points { get; set; }
        public int Wins { get; set; }
        public int Losses { get; set; }
        public int totalPointsScored { get; set; }
        public int totalPointsConceded { get; set; }
        public List<GameInfo> Games { get; set; } // Lista svih utakmica

        public TeamStats()
        {
            Points = 0;
            Wins = 0;
            Losses = 0;
            Games = new List<GameInfo>();
        }
        public Tuple<int, int> AveragePoints()
        {
            if (Games.Count == 0)
            {
                return new Tuple<int, int>(0, 0);
            }


            int averagePointsScored = (int)(this.totalPointsScored / Games.Count);
            int averagePointsConceded = (int)(this.totalPointsConceded / Games.Count);

            return new Tuple<int, int>(averagePointsScored, averagePointsConceded);
        }
       
    }
}
