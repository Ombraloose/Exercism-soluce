class RemoteControlCar
{
    private int _battery = 100;
    private int _meterTraveled = 0;
    public static RemoteControlCar Buy()
    {
        var NewCar = new RemoteControlCar();
        return NewCar;
    }

    public string DistanceDisplay()
    {
        
        return $"Driven {_meterTraveled} meters";
        
    }

    public string BatteryDisplay()
    {
       if (_battery == 0) {
           return "Battery empty";
       }
        else {
            return $"Battery at {_battery}%";
        }
    }

    public void Drive()
    {
        if (_battery > 0){
            _meterTraveled = _meterTraveled +20;
            _battery -= 1;
            DistanceDisplay();
            BatteryDisplay();
        }
}
}
