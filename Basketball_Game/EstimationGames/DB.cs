using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace EstimationGames
{
    internal class DB
    {
        private string exsibitions;
        private string groups;

        public string Exsibitions { get => exsibitions; private set => exsibitions = value; }
        public string Groups { get => groups; private set => groups = value; }

        private DB()
        {
            string exs = "exibitions";
            string group = "groups";
            readFromJson(exs);
            readFromJson(group);
        }

        private static DB instance = null;
        private static readonly object key = new object();
        public static DB Instance
        {
            get
            {
                if (instance == null)
                    lock (key)
                    {
                        if (instance == null)
                        {
                            instance = new DB();
                        }
                    }
                return instance;
            }
        }

        private void readFromJson(string name)
        {
            string directory = Directory.GetParent(Environment.CurrentDirectory).Parent.Parent.Parent.Parent.FullName;
            string filePath;
            bool isGroup = false;

            if (name.ToLower().Equals("exibitions"))
                filePath = Path.Combine(directory, "exibitions.json");
            else
            {
                filePath = Path.Combine(directory, "groups.json");
                isGroup = true;
            }

            try
            {
                var jsonString = File.ReadAllText(filePath);
                if (isGroup)
                    Groups = jsonString;
                else
                    Exsibitions = jsonString;
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Greška pri čitanju datoteke: {ex.Message}");
            }
        }

        public Dictionary<string, List<GameInfo>> GetExsibition()
        {
            if (Exsibitions != null)
            {
                var exs = JsonSerializer.Deserialize<Dictionary<string, List<JsonElement>>>(Exsibitions);
                var result = new Dictionary<string, List<GameInfo>>();

                foreach (var team in exs)
                {
                    var games = new List<GameInfo>();
                    foreach (var gameElement in team.Value)
                    {
                        var game = new GameInfo(
                            gameElement.GetProperty("Date").GetString(),
                            gameElement.GetProperty("Opponent").GetString(),
                            gameElement.GetProperty("Result").GetString()
                        );
                        games.Add(game);
                    }
                    result.Add(team.Key, games);
                }
                return result;
            }
            return new Dictionary<string, List<GameInfo>>();
        }

        public Team GetTeamByIsoCode(string isoCode)
        {
            var groups = GetGroups();

            foreach (var group in groups.Values)
            {
                var team = group.FirstOrDefault(t => t.IsoCode == isoCode);
                if (team != null)
                {
                    return team;
                }
            }

            return null; // Ili bacite izuzetak ako želite da tretirate kao grešku
        }
        public Dictionary<string, List<Team>> GetGroups()
        {
            if (Groups != null)
            {
                // Deserijalizacija JSON-a u Dictionary gde je vrednost lista JsonElement objekata
                var groupsJson = JsonSerializer.Deserialize<Dictionary<string, List<JsonElement>>>(Groups);
                var result = new Dictionary<string, List<Team>>();

                foreach (var group in groupsJson)
                {
                    var groupList = new List<Team>();
                    foreach (var groupElement in group.Value)
                    {
                        var Newgroup = new Team(
                            groupElement.GetProperty("Team").GetString(),
                            groupElement.GetProperty("ISOCode").GetString(),
                            groupElement.GetProperty("FIBARanking").GetInt32()
                        );
                        groupList.Add(Newgroup);
                    }
                    result.Add(group.Key, groupList);
                }
                return result;
            }
            return new Dictionary<string, List<Team>>();
        }



        public string GetGroupForTeam(string teamIsoCode)
        {
            if (Groups != null)
            {
                var groups = GetGroups(); // Pretpostavljamo da GetGroups() vraća Dictionary<string, List<Team>>

                foreach (var group in groups)
                {
                    var groupName = group.Key;
                    var groupTeams = group.Value;

                    foreach (var team in groupTeams)
                    {
                        if (team.IsoCode == teamIsoCode)
                        {
                            return groupName;
                        }
                    }
                }
            }

            return "Team not found"; // Ako tim nije pronađen u nijednoj grupi
        }



        // Daj mi fiba rank na osnovu isoCode-a
        public String GetNameByIsoCode(string isoCode)
        {
            var groups = GetGroups(); // Assuming GetGroups returns the dictionary of groups

            foreach (var group in groups.Values)
            {
                foreach (var team in group)
                {
                    if (team.IsoCode.Equals(isoCode, StringComparison.OrdinalIgnoreCase))
                    {
                        return team.TeamName;
                    }
                }
            }

            throw new ArgumentException($"ISO code {isoCode} not found.");
        }
        // na osnovu grupe i isoCoda daj rank fiba
        


       
        
        

    }
}
