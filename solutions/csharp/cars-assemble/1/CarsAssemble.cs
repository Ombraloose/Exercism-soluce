static class AssemblyLine
{
    public static double SuccessRate(int speed)
    {
        double successRate;
        if (speed >= 1 && speed <= 4) {
            successRate = 1.00;
            return successRate;
        }
        else if (speed == 0)
        {
            successRate = 0.0;
            return successRate;
        }
        else if (speed >= 5 && speed <= 8)
        {
            return 0.9;
        }
        else if (speed == 9)
        {
            successRate = 0.8;
            return successRate;
        }
        else 
        {
            successRate = 0.77;
            return successRate;
        }
    }
    
    public static double ProductionRatePerHour(int speed)
    {
        double successRate;
        double totalProduction;
        if (speed >= 1 && speed <= 4)
        {
            successRate = 1.0;
            totalProduction = speed * 221 * successRate;
            double finalProduction = Math.Round(totalProduction, 1);
            return finalProduction;
        }
        else if (speed == 0)
        {
            totalProduction = speed * 221;
            double finalProduction = Math.Round(totalProduction, 1);
            return finalProduction;
        }
        else if (speed >= 5 && speed <= 8)
        {
            successRate = 0.9;
            totalProduction = speed * 221 * successRate;
            double finalProduction = Math.Round(totalProduction, 1);
            return finalProduction;
        }
        else if (speed == 9)
        {
            successRate = 0.8;
            totalProduction = speed * 221 * successRate;
            double finalProduction = Math.Round(totalProduction, 1);
            return finalProduction;
        }
        else 
        {
            successRate = 0.77;
            totalProduction = speed * 221 * successRate;
            double finalProduction = Math.Round(totalProduction, 1);
            return finalProduction;
        }
    }

    public static int WorkingItemsPerMinute(int speed)
    {
        double TakeItemsPerMinutes = ProductionRatePerHour(speed) / 60;
        int itemsPerMinutes = (int)TakeItemsPerMinutes;
        
        return itemsPerMinutes;
    }
}
