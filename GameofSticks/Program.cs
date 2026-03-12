using System;


namespace GameOfSticks
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Game game = new Game(20);
                game.StartGame();
            }
            catch (ArgumentException e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }
}
