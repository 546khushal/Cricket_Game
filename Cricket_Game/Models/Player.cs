using System;

namespace Cricket_Game.Models
{
    public interface IPlayer
    {
        string Name { get; set; }
        int Run { get; set; }
        bool IsOut { get; set; }
    }

    public class Player : IPlayer
    {
        public string Name { get; set; }
        public int Run { get; set; }
        public bool IsOut { get; set; }

        public Player(string name)
        {
            Name = name;
            Run = 0;
            IsOut = false;
        }
    }
}
