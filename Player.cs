namespace ClassObjectMethods
{
    public class Player
    {
        public string PlayerName = "Unknown";
        public int Level = 5;
        public string Health = "Good";

        public Player()
        {
            Console.WriteLine($"Default constructor has been called: ");
        }

        public Player(string playerName, int level, string health)
        {
            PlayerName = playerName;
            Level = level;
            Health = health;
        }
    }
}