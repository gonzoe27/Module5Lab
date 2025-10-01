using System;

using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

using System.Text;

using System.Threading.Tasks;

//we are creating a new "box called module5lab"
namespace Module5Lab
{
    internal class Player
    {
        private string name;

        private int score;

        private int livesLeft;

        public Player()
        {
            
        }

        public Player(string name)
        {
            this.name = name;
        }

        public Player(string name, int startingLives)
        {
            this.name = name;
            livesLeft = startingLives;
        }
        public int GetScore()
        {
            return score;
        }

        public void Addpoints(int totalPoints)
        {
            score += totalPoints;
        }

        public void Kill()
        {
            //We make sure the can't get negative Lives.
            if (livesLeft > 0)
            {
                livesLeft--;
            }
        }

        public int GetLivesLeft()
        {
            return livesLeft;
        }


    }//end class

}//end namespace