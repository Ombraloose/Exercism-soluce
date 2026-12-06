class RemoteControlCar
{
    int speed = 0;
    int batteryDrain = 0;
    int battery = 100;
    int totalDistance = 0;
    
    public RemoteControlCar(int speed , int batteryDrain){
        this.speed = speed;
        this.batteryDrain = batteryDrain;
    }

    public bool BatteryDrained()
    {
        return this.battery < this.batteryDrain;
    }

    public int DistanceDriven()
    {
        return this.totalDistance;
    }

    public void Drive()
    {
        if (BatteryDrained() == false){
            this.totalDistance = this.totalDistance + this.speed;
            this.battery = this.battery - this.batteryDrain;
        }
    }

    public static RemoteControlCar Nitro()
    {
        RemoteControlCar nitro = new RemoteControlCar(50, 4);
        return nitro;
    }
}

class RaceTrack
{
    int raceTrack = 0;

    public RaceTrack(int raceTrack){
        this.raceTrack = raceTrack;
    }

    public bool TryFinishTrack(RemoteControlCar car)
    {
        while (car.BatteryDrained() == false)
        {
            car.Drive();
        }
        if (car.DistanceDriven() >= this.raceTrack){
            return true;
        }
        else {
            return false;
        }
    }
}
