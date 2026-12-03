public class Lasagna
{
    //Fonction qui renvoie 40 (le temps de cuisson)
    public int ExpectedMinutesInOven() => 40;
    //Fonction qui calcul le temps de cuisson restante
    public int RemainingMinutesInOven(int Minute) => 40 - Minute; 
    // Temps de preparation
    public int PreparationTimeInMinutes(int lasagnaLayer) => lasagnaLayer * 2;
    // Le temps ecouler pour la prépa
    public int ElapsedTimeInMinutes(int Layer, int TimeSpendInOven) => Layer * 2 + TimeSpendInOven;

    
    
    
}
