using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstimationGames
{
    internal class GameInfo
    {
        private DateTime dateofGame;
        private String opponent;
        private Tuple<int, int> result;



        //property 
        public DateTime DateofGame { get => dateofGame; set => dateofGame = value; }
        public String Opponent { get => opponent; set => opponent = value; }
        public Tuple<int, int> Result { get => result; set => result = value; }

        public GameInfo(String dateofGame, String opponet, String result)
        {
            this.DateofGame = changeTypeDate(dateofGame);
            this.Opponent = opponet;
            this.Result = changeTypeResult(result);
           
        }
        public GameInfo(String dateofGame, String opponet, int value1, int value2)
        {
            this.DateofGame = changeTypeDate(dateofGame);
            this.Opponent = opponet;
            Result = Tuple.Create(value1, value2);

        }

        private Tuple<int, int> changeTypeResult(string result)
        {
            
            if (string.IsNullOrEmpty(result))
            {
                throw new ArgumentException("Result cannot be null or empty.");
            
            }

            string[] parts = result.Split('-');
            if (parts.Length != 2)
            {
                throw new FormatException("Result string is not in the expected format.");
               
            }

            int resultHome = int.Parse(parts[0].Trim());
            int resultGuest = int.Parse(parts[1].Trim());

            return Tuple.Create(resultHome, resultGuest);
        }
        private DateTime changeTypeDate(String dateOfGame) => DateTime.ParseExact(dateOfGame, "dd/MM/yy", CultureInfo.InvariantCulture);
        
    }
}
