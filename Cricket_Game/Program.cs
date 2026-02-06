using Cricket_Game.Logic;
using Cricket_Game.Models;
using Cricket_Game.Utility;
using System;
using System.Collections.Generic;

namespace Cricket_Game
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // ---------- CREATE TEAMS ----------
                Team team1 = TeamFactory.CreateIndiaTeam();
                Team team2 = TeamFactory.CreateAustraliaTeam();
                Team team3 = TeamFactory.CreateEnglandTeam();

                // OR get all teams at once
                List<Team> teams = TeamFactory.GetAllTeams();


                // ---------- SET OVERS ----------
                Console.Write("Enter Overs: ");
                int overs;
                while (true)
                {
                    Console.Write("Enter number of overs: ");
                    string input = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(input))
                    {
                        Console.WriteLine("Overs cannot be empty. Please enter a number.");
                        continue;
                    }

                    if (!int.TryParse(input, out overs))
                    {
                        Console.WriteLine("Invalid input. Please enter numbers only.");
                        continue;
                    }

                    if (overs <= 0)
                    {
                        Console.WriteLine("Overs must be greater than 0.");
                        continue;
                    }

                    break;
                }

                CricketGame game = new CricketGame(overs);

                // ---------- MATCH 1: India vs Australia ----------
                Console.WriteLine("\nMATCH 1: India vs Australia");

                Team tossWinner = (Team)game.DoToss(team1, team2);
                Team tossLoser = tossWinner == team1 ? team2 : team1;

                Console.WriteLine($"{tossWinner.TeamName} won the toss");
                Console.WriteLine("1. Batting\n2. Bowling");
                int choice;
                while (true)
                {
                    Console.Write("Enter number of overs: ");
                    string input = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(input) || !int.TryParse(input, out choice))
                    {
                        Console.WriteLine("Invalid input.Please enter a number.");
                        continue;
                    }
                    if (choice != 1 && choice != 2)
                    {
                        Console.WriteLine("Please Enter right choice(1 or 2)");
                        continue;
                    }

                    break;
                }


                Team firstBat = choice == 1 ? tossWinner : tossLoser;
                Team secondBat = choice == 1 ? tossLoser : tossWinner;

                // ---------- FIRST INNINGS ----------
                Console.WriteLine(new string('=', 80));
                Console.WriteLine($"\nFIRST INNINGS: {firstBat.TeamName} Batting   ||  {secondBat.TeamName} Bowling\n");
                Console.WriteLine(new string('=', 80));

                game.PlayMatch(firstBat, secondBat);
                game.ShowScorecard(firstBat);

                Console.WriteLine(new string('=', 80));
                // ---------- SECOND INNINGS ----------
                Console.WriteLine($"\nSECOND INNINGS: {secondBat.TeamName} Batting   ||  {firstBat.TeamName} Bowling\n");
                Console.WriteLine(new string('=', 80));

                game.PlayMatch(secondBat, firstBat, firstBat.TotalScore);
                game.ShowScorecard(secondBat);

                // ---------- MATCH WINNER ----------
                Team matchWinner;
                if (firstBat.TotalScore > secondBat.TotalScore)
                    matchWinner = firstBat;
                else if (secondBat.TotalScore > firstBat.TotalScore)
                    matchWinner = secondBat;
                else
                    matchWinner = null; // tie

                if (matchWinner != null)
                    Console.WriteLine($"\nMATCH WINNER: {matchWinner.TeamName}");
                else
                    Console.WriteLine("\nMATCH TIED!");

                // Reset teams for final match
                game.ResetTeam(team1);
                game.ResetTeam(team2);
                game.ResetTeam(team3);


                // ---------- FINAL MATCH: Winner vs England ----------
                Team finalTossWinner = (Team)game.DoToss(matchWinner ?? team1, team3);
                Team finalTossLoser = finalTossWinner == team3 ? matchWinner : team3;
                Console.WriteLine(new string('*', 120));
                Console.WriteLine($"\n{finalTossWinner.TeamName} won the toss");
                Console.WriteLine("1. Batting\n2. Bowling");
                int finalChoice;
                while (true)
                {
                    Console.Write("Enter number of overs: ");
                    string input = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(input) || !int.TryParse(input, out finalChoice))
                    {
                        Console.WriteLine("Invalid input.Please enter a number.");
                        continue;
                    }
                    if (finalChoice != 1 && finalChoice != 2)
                    {
                        Console.WriteLine("Please Enter right choice(1 or 2)");
                        continue;
                    }

                    break;
                }


                Team finalFirstBat = finalChoice == 1 ? finalTossWinner : finalTossLoser;
                Team finalSecondBat = finalChoice == 1 ? finalTossLoser : finalTossWinner;

                // ---------- final first INNINGS ----------
                Console.WriteLine(new string('=', 80));
                Console.WriteLine($"\nFIRST INNINGS: {finalFirstBat.TeamName} Batting   ||  {finalSecondBat.TeamName} Bowling\n");
                Console.WriteLine(new string('=', 80));
                game.PlayMatch(finalFirstBat, finalSecondBat);
                game.ShowScorecard(finalFirstBat);

                // ---------- final second INNINGS ----------
                Console.WriteLine(new string('=', 80));
                Console.WriteLine($"\nSECOND INNINGS: {finalSecondBat.TeamName} Batting   ||  {finalFirstBat.TeamName} Bowling\n");
                Console.WriteLine(new string('=', 80));
                game.PlayMatch(finalSecondBat, finalFirstBat, finalFirstBat.TotalScore);
                game.ShowScorecard(finalSecondBat);

                // ---------- final winner ----------
                if (finalFirstBat.TotalScore > finalSecondBat.TotalScore)
                    Console.WriteLine($"\n************ FINAL CHAMPION: {finalFirstBat.TeamName} ***************");
                else if (finalSecondBat.TotalScore > finalFirstBat.TotalScore)
                    Console.WriteLine($"\n************ FINAL CHAMPION: {finalSecondBat.TeamName} ***************");
                else
                    Console.WriteLine("\n************ FINAL MATCH TIED! NO CHAMPION ***************");

                Console.WriteLine("\nPress ENTER to exit...");
                Console.ReadLine();
            }
            catch (Exception ex) { 
                Console.WriteLine(ex.ToString()); 
            }
        }
    }
}
