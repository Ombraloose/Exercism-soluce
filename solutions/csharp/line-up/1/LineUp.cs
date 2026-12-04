public static class LineUp
{
    public static string Format(string name, int number)
    {
        int lastNumber = number % 10;
        int WrongLastNumber = number % 100;
        if (lastNumber == 1 && WrongLastNumber != 11)
        {
            /*string reply*/ 
            return $"{name}, you are the {number}st customer we serve today. Thank you!";
        }
        else if (lastNumber == 2 && WrongLastNumber != 12)
        {
            /*string reply*/ 
            return $"{name}, you are the {number}nd customer we serve today. Thank you!";
        }
        else if (lastNumber == 3 && WrongLastNumber != 13)
        {
            /*string reply*/ 
            return $"{name}, you are the {number}rd customer we serve today. Thank you!";
        }
        else
        {
            /*string reply*/ 
            return $"{name}, you are the {number}th customer we serve today. Thank you!";
        }
    }
}
