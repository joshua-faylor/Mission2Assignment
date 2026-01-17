namespace Mission2Assignment
{
    internal class DiceRollTools
    {
        // create new array with length of 11
        private int[] rollCounts = new int[11];
        public void RollDice(int numRolls)
        {
            // create random class
            Random rand = new Random();
            // for loop to calculate the total for both dice rolls per how many times the user wants to simulate
            for (int i = 0; i < numRolls; i++)
            {
                // two dice rolls between 1 and 6
                int die1 = rand.Next(1, 7);
                int die2 = rand.Next(1, 7);
                // calculate the total adding both dice
                int total = die1 + die2;
                
                // update by adding 1 to the correct index in the array 
                rollCounts[total - 2]++;
            }
        }

        public void PrintResults(int numRolls)
        {
            // print headers
            Console.WriteLine("DICE ROLLING SIMULATION RESULTS");
            Console.WriteLine("Each * represents 1% of the total number of rolls.");
            Console.WriteLine("Total number of rolls = " + numRolls);
            
            // array to store the printed number of stars per dice roll total
            string[] printStars = new string[11];
            
            // for loop to determine the number of stars and then adds to the array above the number of stars needed
            for (int i = 0; i < rollCounts.Length; i++)
            {
                double percentage = (rollCounts[i] / (double)numRolls) * 100;
                int starCount = (int)Math.Round(percentage);

                printStars[i] = new string('*', starCount);
            }
            
            // for loop to print the final results, including the dice roll totals and access to the array to display the number of stars
            for (int total = 2; total <= 12; total++)
            {
                Console.WriteLine(total + ": " + printStars[total - 2]);
            }
        }

    }
}
