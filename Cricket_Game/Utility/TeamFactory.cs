using System.Collections.Generic;
using Cricket_Game.Models;

namespace Cricket_Game.Utility
{
    public static class TeamFactory
    {

        //for (int i = 1; i <= 7; i++)
            //{
            //    team1.Players.Add(new Player("IND_P" + i));
            //    team2.Players.Add(new Player("AUS_P" + i));
            //    team3.Players.Add(new Player("ENG_P" + i));
            //}
        public static Team CreateIndiaTeam()
        {
            Team team = new Team("India");
            team.Players.Add(new Player("Virat Kohli"));
            team.Players.Add(new Player("Rohit Sharma"));
            team.Players.Add(new Player("KL Rahul"));
            team.Players.Add(new Player("Rishabh Pant"));
            team.Players.Add(new Player("Jasprit Bumrah"));
            team.Players.Add(new Player("Ravindra Jadeja"));
            team.Players.Add(new Player("Hardik Pandya"));
            return team;
        }

        public static Team CreateAustraliaTeam()
        {
            Team team = new Team("Australia");
            team.Players.Add(new Player("David Warner"));
            team.Players.Add(new Player("Steve Smith"));
            team.Players.Add(new Player("Marnus Labuschagne"));
            team.Players.Add(new Player("Glenn Maxwell"));
            team.Players.Add(new Player("Pat Cummins"));
            team.Players.Add(new Player("Mitchell Starc"));
            team.Players.Add(new Player("Marcus Stoinis"));
            return team;
        }

        public static Team CreateEnglandTeam()
        {
            Team team = new Team("England");
            team.Players.Add(new Player("Joe Root"));
            team.Players.Add(new Player("Ben Stokes"));
            team.Players.Add(new Player("Jos Buttler"));
            team.Players.Add(new Player("Jonny Bairstow"));
            team.Players.Add(new Player("Jofra Archer"));
            team.Players.Add(new Player("Chris Woakes"));
            team.Players.Add(new Player("Sam Curran"));
            return team;
        }

        public static List<Team> GetAllTeams()
        {
            return new List<Team>
            {
                CreateIndiaTeam(),
                CreateAustraliaTeam(),
                CreateEnglandTeam()
            };
        }
    }
}

