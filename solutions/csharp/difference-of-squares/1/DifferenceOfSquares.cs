public static class DifferenceOfSquares
{
    public static int CalculateSquareOfSum(int max)
    {
        int somme = 0;
        for (int i = 1; i <= max; i++){
            somme += i;
        }
        int result = somme * somme;
        return result;
    }

    public static int CalculateSumOfSquares(int max)
    {
        int somme = 0;
        for (int i = 1; i <= max; i++){
            somme += i * i ;
        }
        int result = somme;
        return result;
        
    }

    public static int CalculateDifferenceOfSquares(int max)
    {
        int finalResult = CalculateSquareOfSum(max) - CalculateSumOfSquares(max);
        return finalResult;
    }
}