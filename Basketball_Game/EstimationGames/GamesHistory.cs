using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstimationGames
{
    internal class GamesHistory
    {
        private Dictionary<string, List<GameInfo>> gamesDictionary;
        public Dictionary<string, List<GameInfo>> gamesFromGroup; //dodato zato sto je potrebno za zreb.

        // Konstruktor koji prima Dictionary<string, List<GameInfo>>
        public GamesHistory(Dictionary<string, List<GameInfo>> initialGames)
        {
            gamesDictionary = initialGames;
            gamesFromGroup = new Dictionary<string, List<GameInfo>>();
        }

        // Metoda za dodavanje igre u glavni dictionary
        public void AddGame(string key, GameInfo game)
        {
            if (gamesDictionary.ContainsKey(key))
            {
                gamesDictionary[key].Add(game);
            }
            else
            {
                gamesDictionary[key] = new List<GameInfo> { game };
            }
        }

        // Metoda za dodavanje igre u dictionary za grupnu fazu
        public void AddGameGroup(string key, GameInfo game)
        {
            if (gamesFromGroup.ContainsKey(key))
            {
                gamesFromGroup[key].Add(game);
            }
            else
            {
                gamesFromGroup[key] = new List<GameInfo> { game };
            }
        }

        // Metoda za brisanje igara iz glavnog dictionary-ja ako je ekipa ispala
        public bool RemoveGames(string key)
        {
            if (gamesDictionary.ContainsKey(key))
            {
                return gamesDictionary.Remove(key); // Vraća true ako je ključ pronađen i uspešno uklonjen
            }
            return false; // Vraća false ako ključ nije pronađen
        }

        // Metoda za dobijanje svih igara za dati ključ iz glavnog dictionary-ja
        public List<GameInfo> GetGames(string key)
        {
            if (gamesDictionary.ContainsKey(key))
            {
                return gamesDictionary[key];
            }
            return new List<GameInfo>(); // Vraća praznu listu ako ključ ne postoji
        }

        // Metoda za dobijanje svih igara za dati ključ iz dictionary-ja za grupnu fazu
        public List<GameInfo> GetGamesFromGroup(string key)
        {
            if (gamesFromGroup.ContainsKey(key))
            {
                return gamesFromGroup[key];
            }
            return new List<GameInfo>(); // Vraća praznu listu ako ključ ne postoji
        }

        // Metoda za dobijanje svih ključeva iz glavnog dictionary-ja
        public List<string> GetAllKeys()
        {
            return gamesDictionary.Keys.ToList();
        }
    }
}
