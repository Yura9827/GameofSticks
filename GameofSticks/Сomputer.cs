using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameOfSticks
{
    internal class Computer : IPlayer
    {

        private Random random = new Random();

        public int MakeMove(int sticksCount)
        {
            int randomSticks;

            if(sticksCount >= 3)
            {
                randomSticks = random.Next(1, 4);
            } 
            else
            {
                randomSticks = random.Next(1, sticksCount + 1);
            }

            Console.WriteLine($"Computer takes {randomSticks} sticks\n");
            
            return randomSticks;
        }
    }
}
