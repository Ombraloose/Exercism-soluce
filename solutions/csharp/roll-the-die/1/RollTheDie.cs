public class Player
{
    public int RollDie()
    {
        var random = new Random();
        int RollResult = random.Next(1, 19);
        return RollResult;
    }

    public double GenerateSpellStrength()
    {
        var RandomPower = new Random();
        double PowerResult = RandomPower.NextDouble() * 100;
        return PowerResult;
    }
}
