using Mission2Assignment;

public class Program
{
    public static void Main(string[] args)
    {
        DiceRollTools tools = new DiceRollTools();
        
        int numRolls = 0;

        Console.WriteLine("Welcome to the dice throwing simulator!");

        Console.WriteLine("How many dice rolls would you like to simulate? ");
        numRolls = int.Parse(Console.ReadLine());

        tools.RollDice(numRolls);

        tools.PrintResults(numRolls);

        Console.WriteLine("Thank you for using the dice throwing simulator. Goodbye!");
    }
}