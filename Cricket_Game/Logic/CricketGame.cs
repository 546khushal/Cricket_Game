using System;
using System.Collections.Generic;
using Cricket_Game.Models;

namespace Cricket_Game.Logic
{
    public class CricketGame
    {
        private Random rnd = new Random();
        public int Overs { get; set; }

        public CricketGame(int overs)
        {
            Overs = overs;
        }

        // ---------- TOSS ----------
        public ITeam DoToss(ITeam t1, ITeam t2)
        {
            int toss = rnd.Next(1, 3);
            Console.WriteLine("\nToss Result: " + (toss == 1 ? "HEAD" : "TAIL"));
            return toss == 1 ? t1 : t2;
        }

        // ---------- SELECT 3 BOWLERS ----------
        public List<Player> SelectBowlers(ITeam team)
        {
            List<Player> bowlers = new List<Player>();

            Console.WriteLine($"\nPlayers of {team.TeamName}");
            for (int i = 0; i < team.Players.Count; i++)
            {
                Console.WriteLine($"{i + 1} -> {team.Players[i].Name}");
            }

            while (bowlers.Count < 3)
            {
                Console.Write("Enter Bowler Name or Index: ");
                string input = Console.ReadLine().Trim();

                Player selectedPlayer = null;

                //If input is a number → index
                if (int.TryParse(input, out int index))
                {
                    index--;
                    if (index >= 0 && index < team.Players.Count)
                    {
                        selectedPlayer = team.Players[index];
                    }
                }
                //Else → name
                else
                {
                    string name = input.ToUpper();
                    selectedPlayer = team.Players
                        .Find(p => p.Name.ToUpper() == name);
                }

                //Validation
                if (selectedPlayer != null && !bowlers.Contains(selectedPlayer))
                {
                    bowlers.Add(selectedPlayer);
                    Console.WriteLine($"{selectedPlayer.Name} added as bowler");
                }
                else
                {
                    Console.WriteLine("Invalid or duplicate bowler, try again");
                }
            }

            return bowlers;
        }


        // ---------- BALL OUTCOME ----------
        public string GenerateBallOutcome()
        {
            string[] outcomes = { "0", "1", "2", "3", "4", "6", "N", "W" };
            return outcomes[rnd.Next(outcomes.Length)];
        }

        // ---------- RESET TEAM ----------
        public void ResetTeam(ITeam team)
        {
            team.TotalScore = 0;
            team.WicketsLost = 0;
            foreach (var p in team.Players)
            {
                p.Run = 0;
                p.IsOut = false;
            }
        }

        // ---------- PLAY MATCH ----------
        public void PlayMatch(ITeam batting, ITeam bowling, int target = -1)
        {
            try
            {
                int strikerIndex = 0;
                int nonStrikerIndex = 1;
                int nextBatsmanIndex = 2;
                int bowlerIndex = 0;

                List<Player> bowlers = SelectBowlers(bowling);

                if (target != -1)
                {
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine($"\nTarget to win: {target + 1} runs\n");
                    Console.ResetColor();
                }
                for (int over = 1; over <= Overs; over++)
                {
                    Console.WriteLine($"\n--- OVER {over} ---");
                    int validBalls = 0;

                    while (validBalls < 6)
                    {
                        if (batting.WicketsLost >= batting.Players.Count - 1) return;

                        Player striker = batting.Players[strikerIndex];
                        Player bowler = bowlers[bowlerIndex % 3];//remainder all index 0,1,2 0,1,2

                        Console.WriteLine($"======  Ball {over}.{validBalls + 1} =========");
                        Console.WriteLine($"Bowler: {bowler.Name}    ||   Batsman: {striker.Name}");
                        Console.WriteLine("Press ENTER to bowl...");
                        Console.ReadLine();

                        string outcome = GenerateBallOutcome();
                        Console.WriteLine($"Outcome: {outcome}");

                        if (outcome == "W")
                        {

                            striker.IsOut = true;
                            batting.WicketsLost++;
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine($"{striker.Name} OUT!");
                            Console.ResetColor();

                            strikerIndex = nextBatsmanIndex;
                            nextBatsmanIndex++;
                            validBalls++;
                        }
                        else if (outcome == "N")
                        {

                            string outcomeN = GenerateBallOutcome();

                            if (outcomeN != "N" && outcomeN != "W" && outcomeN != "0")
                            {
                                int run = int.Parse(outcomeN);

                                striker.Run += run;
                                batting.TotalScore += run + 1;

                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine($"Free Hit Runs: {run}\n");
                                Console.ResetColor();


                                if (run == 1 || run == 3)
                                {
                                    if (run % 2 == 1)
                                    {
                                        int temp = strikerIndex;
                                        strikerIndex = nonStrikerIndex;
                                        nonStrikerIndex = temp;
                                    }
                                }


                            }
                            else
                            {
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.WriteLine("NO BALL! +1 Run");
                                Console.ResetColor();
                                //striker.Run += 1;
                                batting.TotalScore += 1;

                            }
                        }
                        else
                        {

                            int run = int.Parse(outcome);
                            striker.Run += run;
                            batting.TotalScore += run;
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine($"Run Scored: {run}");
                            Console.ResetColor();
                            if (run % 2 == 1)
                            {
                                int temp = strikerIndex;
                                strikerIndex = nonStrikerIndex;
                                nonStrikerIndex = temp;
                            }
                            validBalls++;
                        }

                        // ---------- Display score and target info ----------
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        Console.WriteLine($"\nCurrent Score: {batting.TotalScore} | Wickets: {batting.WicketsLost}");
                        if (target != -1)
                        {
                            int runsRemaining = target - batting.TotalScore;
                            if (runsRemaining < 0) runsRemaining = 0;
                            Console.WriteLine($"Target: {target + 1} | Runs remaining to win: {runsRemaining}\n");
                        }
                        else
                        {
                            Console.WriteLine();
                        }
                        Console.ResetColor();

                        // Check if target achieved
                        if (target != -1 && batting.TotalScore > target)
                        {
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            int wicketsRemaining = batting.Players.Count - 1 - batting.WicketsLost;
                            Console.WriteLine($"\n{batting.TeamName} WON by {wicketsRemaining} wicket{(wicketsRemaining > 1 ? "s" : "")}!");
                            Console.ResetColor();
                            return;
                        }




                    }
                    bowlerIndex++;
                    int swap = strikerIndex;
                    strikerIndex = nonStrikerIndex;
                    nonStrikerIndex = swap;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        // ---------- SHOW SCORECARD ----------
        public void ShowScorecard(ITeam team)
        {
            try
            {
                Console.WriteLine($"\n{team.TeamName} SCORECARD");
                Console.WriteLine("----------------------------");
                foreach (var p in team.Players)
                    Console.WriteLine($"{p.Name} : {p.Run} Runs {(p.IsOut ? "(Out)" : "(Not Out)")}");

                Console.WriteLine($"WICKETS LOST: {team.WicketsLost}");
                Console.WriteLine($"TOTAL SCORE : {team.TotalScore}");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
