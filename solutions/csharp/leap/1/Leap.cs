public static class Leap
{
    public static bool IsLeapYear(int year)
    {
        double bissextileYear = year;
        double arrondie = Math.Round(bissextileYear, 0);
        bool IsBissextileYear = true;
        if (bissextileYear % 4 == 0 && bissextileYear % 100 != 0 || bissextileYear % 400 == 0)
        {
            return IsBissextileYear;
        }
        else
        {
            return !IsBissextileYear;
        }
        
       
    }
}