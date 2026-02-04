using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstimationGames
{
    internal class Team
    {
       private String teamName; //full name 
       private String Isocode;
       private int fibaRanking;

        public Team(String team, String isocode, int fibaRanking)
        {
            this.teamName = team;
            IsoCode = isocode;
            this.fibaRanking = fibaRanking;
        }


        /// private int Changetype(String fibaRanking) => int.Parse(fibaRanking);
      
        public string IsoCode { get => Isocode; set => Isocode = value; }
        public int FibaRanking { get => fibaRanking; set => fibaRanking = value; }
        public string TeamName { get => teamName; set => teamName = value; }
    }
}
