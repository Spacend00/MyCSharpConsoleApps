using System;

namespace FindNumberGame.Services
{
    internal class GameService
    {
        public string GameSer(string input, int randomNum) 
        {
            string result = null;
            if (!int.TryParse(input, out int num))
            {
                result = "Please enter a valid number";
            }
            else if (num < randomNum)  result = "UP"; 
            else if (num > randomNum)  result = "DOWN";
            else if (num == randomNum) result = "-You Win-";
            return result;
        }

        internal int RandomNum()
        {
            Random rnd = new Random();
            int rndNum = rnd.Next(1, 101);
            return rndNum;            
        }

        internal int CurrentHealth(int health)
        {
            health -= 1;
            return health;
        }      
    }
}
