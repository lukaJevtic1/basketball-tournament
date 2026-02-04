using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstimationGames
{
    internal class TeamRanking
    {
        
        
            public string IsoCode { get; set; }
            public int Points { get; set; }
            public int GoalDifference { get; set; }
            public int PointsScored { get; set; }
            public int Rank { get; set; } // Added Rank property for sorting
        
    }
}
