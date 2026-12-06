static class Appointment
{
    public static DateTime Schedule(string appointmentDateDescription)
    {
        DateTime schedule = DateTime.Parse(appointmentDateDescription);
        return schedule;
    }

    public static bool HasPassed(DateTime appointmentDate)
    {
        if (DateTime.Now > appointmentDate){
            return true;
        }
        else {
            return false;
        }
    }

    public static bool IsAfternoonAppointment(DateTime appointmentDate)
    {
        int AfternoonTime = appointmentDate.Hour;
        if (AfternoonTime >= 12 && AfternoonTime < 18){
            return true;
        }
        else {
            return false;
        }
    }

    public static string Description(DateTime appointmentDate)
    {
        return "You have an appointment on " + appointmentDate.ToString() + ".";
    }

    public static DateTime AnniversaryDate()
    {
        DateTime Anniversary = new DateTime(DateTime.Now.Year, 9, 15, 0 , 0 , 0);
        return Anniversary;
    }
}
