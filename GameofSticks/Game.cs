using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameOfSticks
{
    internal class Game
    {
        private int _totalSticks;
        private GameStatus currentPlayer = GameStatus.User;
        private IPlayer user = new User();
        private IPlayer computer = new Computer();

        public Game(int totalSticks)
        {
            _totalSticks = totalSticks;
        }
        
        public void StartGame()
        {
            Action<string> show = Console.WriteLine;
            show(SticksBoard(_totalSticks));

            GameStatus status = GameStatus.InProgress;
            while (status == GameStatus.InProgress)
            {
                _totalSticks -= MakeTurn();
                show(SticksBoard(_totalSticks));
                currentPlayer = NextPlayer(currentPlayer);
                status = Win();
            }
        }

        public GameStatus NextPlayer(GameStatus player)
        {
            return player == GameStatus.User ? GameStatus.Computer : GameStatus.User;
        }

        public string SticksBoard(int sticks)
        {

            var sb = new StringBuilder();
            for(int i = 0; i < sticks; i++)
            {
                sb.Append("| ");
            }
            return sb.ToString();
        }


        public GameStatus Win()
        {
            if(_totalSticks == 0)
            {
                Console.WriteLine($"Winner - {currentPlayer}");
                return currentPlayer;
            }
            return GameStatus.InProgress;
        }

        public int MakeTurn()
        {
            int take;
            Func<int, int> move;

            if (currentPlayer == GameStatus.User)
                move = user.MakeMove;
            else
                move = computer.MakeMove;

            take = move(_totalSticks);

            return take;
        }

    }
}
