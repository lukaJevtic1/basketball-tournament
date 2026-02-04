using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EstimationGames
{
    internal class CalendarGames
    {
        public DateTime Date { get; set; } // Base date for matches
        public List<Match> Matches { get; set; } = new List<Match>();
        public Dictionary<string, List<Team>> Groups { get; set; }
        //daj mi match-eve za taj dan
        public List<Match> GetMatchesByDate(DateTime date)
        {
            // Filtriranje utakmica koje odgovaraju datumu
            var filteredMatches = Matches
                .Where(match => match.MatchDate.Date == date.Date)
                .ToList();

            return filteredMatches;
        }
        public CalendarGames(Dictionary<string, List<Team>> groups, DateTime startDate)
        {
            Groups = groups;
            Date = startDate; // Set the base date
            GenerateSchedule();
        }

        private void GenerateSchedule()
        {
            foreach (var group in Groups)
            {
                var teams = group.Value;
                var matches = CreateRoundMatches(teams);
                // Assign dates to matches
                int matchDay = 1;
                foreach (var match in matches)
                {
                    // Avoid scheduling a match on the same day
                    match.MatchDate = Date.AddDays(matchDay++); // Use the Date property
                    Matches.Add(match);
                }
              
            }
        }

        private List<Match> CreateRoundMatches(List<Team> teams)
        {
            var matches = new List<Match>();
            int teamCount = teams.Count;

            for (int i = 0; i < teamCount; i++)
            {
                for (int j = i + 1; j < teamCount; j++)
                {
                    matches.Add(new Match
                    {
                        HomeTeam = teams[i],
                        AwayTeam = teams[j]
                    });
                }
            }
            //shakee 
            Shuffle(matches);
            var adjustedMatches = AdjustMatches(matches);

            return adjustedMatches;
        }

        // Fisher-Yates algoritam za izmestanje liste 
        private void Shuffle<T>(List<T> list)
        {
            Random rng = new Random();
            int n = list.Count;
            while (n > 1)
            {
                n--;
                int k = rng.Next(n + 1);
                T value = list[k];
                list[k] = list[n];
                list[n] = value;
            }
        }
        // Popravka rasporeda mečeva da se izbegnu uzastopni dani
        private List<Match> AdjustMatches(List<Match> matches)
        {
            var adjustedMatches = new List<Match>();
            var lastPlayed = new Dictionary<string, DateTime>(); // Kada je tim poslednji put igrao

            foreach (var match in matches)
            {
                // Proverite kada su timovi poslednji put igrali
                DateTime matchDate = DateTime.Now; // Pretpostavimo da se mečevi raspoređuju od danas

                if (lastPlayed.ContainsKey(match.HomeTeam.IsoCode))
                {
                    matchDate = lastPlayed[match.HomeTeam.IsoCode].AddDays(1); // Razmak od dana kada su igrali
                }

                if (lastPlayed.ContainsKey(match.AwayTeam.IsoCode))
                {
                    matchDate = new DateTime(Math.Max(matchDate.Ticks, lastPlayed[match.AwayTeam.IsoCode].AddDays(1).Ticks));
                }

                // Dodajte datum meču i ažurirajte kada su timovi poslednji put igrali
                match.MatchDate = matchDate;
                adjustedMatches.Add(match);
                lastPlayed[match.HomeTeam.IsoCode] = matchDate;
                lastPlayed[match.AwayTeam.IsoCode] = matchDate;
            }

            return adjustedMatches;
        }

    }
}
