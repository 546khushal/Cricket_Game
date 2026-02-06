using System;

namespace Cricket_Game.Utility
{
    public static class Helpers
    {
        public static int GetValidInteger(string message)
        {
            int value;
            Console.Write(message);
            while (!int.TryParse(Console.ReadLine(), out value))
                Console.Write("Invalid input. Enter a number: ");
            return value;
        }
    }
}
