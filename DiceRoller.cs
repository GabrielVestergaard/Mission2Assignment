namespace Mission2Assignment;

public class DiceRoller
{
    public int[] RollDice(int numberOfRolls)
    {
        int[] rollCounts = new int[13];
        Random rand = new Random();

        for (int i = 0; i < numberOfRolls; i++)
        {
            int die1 = rand.Next(1, 7);
            int die2 = rand.Next(1, 7);
            int total = die1 + die2;
            
            rollCounts[total]++;
        }
        
        return rollCounts;
    }
}