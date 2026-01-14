namespace Mission2Assignment;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Welcome to the dice throwing simulator!");
        Console.Write("How many dice rolls would you like to simulate?");
        
        string userInput = Console.ReadLine();
        int numberOfRolls = int.Parse(userInput);
        int[] rollCounts = new int[13]; 
        
        DiceRoller dice = new DiceRoller();
        rollCounts = dice.RollDice(numberOfRolls);
        
        Console.WriteLine("\nDICE ROLLING SIMULATION RESULTS");
        Console.WriteLine("Each \"*\" represents 1% of the total number of rolls.");
        Console.WriteLine($"Total number of rolls = {numberOfRolls}.");

        for (int i = 2; i <= 12; i++)
        {
            int percentage = (int)Math.Round((rollCounts[i] / (double)numberOfRolls) * 100);
            Console.Write(i + ": ");

            for (int j = 0; j < percentage; j++)
            {
                Console.Write("*");
            }

            Console.WriteLine();
        }
        Console.WriteLine("Thank you for using the dice throwing simulator. Goodbye!");
    }
}