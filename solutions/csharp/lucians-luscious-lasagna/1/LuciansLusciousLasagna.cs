public class Lasagna
{
    public int ExpectedMinutesInOven()
    {
        return 40;
    }
    
    public int RemainingMinutesInOven(int TimeElapsed){
        return ExpectedMinutesInOven() - TimeElapsed;
    }
    public int LasagnaLayer = 2;
    public int PreparationTimeInMinutes(int LasagnaLayer){
        return LasagnaLayer * 2;
    }
    public int ElapsedTimeInMinutes(int LasagnaLayer,int TimeSpendInOven){
        return TimeSpendInOven + LasagnaLayer * 2;
    }
    
}
