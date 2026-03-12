using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameOfSticks
{
    internal class User : IPlayer
    {

        public int MakeMove(int sticksCount)
        {
            Console.WriteLine($"Enter number of sticks. Sticks left: {sticksCount}\n");

            string numberOfSticks = Console.ReadLine();

            if (!int.TryParse(numberOfSticks, out int result))
            {
                throw new ArgumentException("You must specify a number.");
            }

            if (result > 3 || result < 1)
                throw new ArgumentException("Incorrect number of sticks entered.");

            if (result > sticksCount)
                throw new ArgumentException("The entered number cannot be greater than the number of sticks.");

            return result;
        }
    }
}
