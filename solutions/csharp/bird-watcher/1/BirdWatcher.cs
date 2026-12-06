class BirdCount
{
    private int[] birdsPerDay;

    public BirdCount(int[] birdsPerDay)
    {
        this.birdsPerDay = birdsPerDay;
    }

    public static int[] LastWeek()
    {
        return new int[] {0 , 2, 5, 3, 7, 8, 4};
    }

    public int Today()
    {
        return this.birdsPerDay[this.birdsPerDay.Length - 1];
    }

    public void IncrementTodaysCount()
    {
        this.birdsPerDay[this.birdsPerDay.Length - 1] += 1;
    }

    public bool HasDayWithoutBirds()
    {
        for (int i = 0; i < this.birdsPerDay.Length; i++){
            if (this.birdsPerDay[i] == 0){
                return true;
            }
        }
        return false;
    }

    public int CountForFirstDays(int numberOfDays)
    {
        int totalOfBirds = 0;
        for (int i = 0; i < numberOfDays; i++){
            totalOfBirds += this.birdsPerDay[i];
        }
        return totalOfBirds;
    }

    public int BusyDays()
    {
        int countOfBusyDay = 0;
        for (int i = 0; i < this.birdsPerDay.Length; i++){
            if (this.birdsPerDay[i] >= 5) {
                countOfBusyDay += 1;
            }
        }
        return countOfBusyDay;
    }
}
