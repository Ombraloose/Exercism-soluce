public static class PhoneNumber
{
    public static (bool IsNewYork, bool IsFake, string LocalNumber) Analyze(string phoneNumber)
    {
        string Indicatif = phoneNumber.Substring(0 , 3);
        string TrueNumber = phoneNumber.Substring(4 , 3);
        string lastNumber = phoneNumber.Substring(8 , 4);

        bool IsNewYork = Indicatif == "212";
        bool IsFake = TrueNumber == "555";
        return (IsNewYork, IsFake, lastNumber);
    }

    public static bool IsFake((bool IsNewYork, bool IsFake, string LocalNumber) phoneNumberInfo)
    {
        return phoneNumberInfo.IsFake;
    }
}
