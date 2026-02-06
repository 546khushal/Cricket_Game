using System;
using System.Collections.Generic;

namespace Cricket_Game.Models
{
    public interface ITeam
    {
        string TeamName { get; set; }
        List<Player> Players { get; set; }
        int TotalScore { get; set; }
        int WicketsLost { get; set; }
    }

    public class Team : ITeam
    {
        public string TeamName { get; set; }
        public List<Player> Players { get; set; }
        public int TotalScore { get; set; }
        public int WicketsLost { get; set; }

        public Team(string name)
        {
            TeamName = name;
            Players = new List<Player>();
            TotalScore = 0;
            WicketsLost = 0;
        }
    }
}
