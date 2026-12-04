static class LogLine
{
    public static string Message(string logLine)
    {
        int charPos = logLine.IndexOf(":");
        string correctSentence = logLine.Substring(charPos + 1);
        correctSentence = correctSentence.Trim();
        return correctSentence;
    }

    public static string LogLevel(string logLine)
    {
        int start = logLine.IndexOf("[") + 1; 
        int end = logLine.IndexOf("]");
        string correctSentence = logLine.Substring(start, end - start);
        correctSentence = correctSentence.ToLower();
        return correctSentence;
    }

    public static string Reformat(string logLine)
    {
        //recuperer ce qu'il y a entre crochet
        int start = logLine.IndexOf("[") + 1 ; 
        int end = logLine.IndexOf("]");
        string logLevel = logLine.Substring(start, end - start);
        //recuperer la phrase
        int startSentence = logLine.IndexOf(":") + 1;
        string Sentence = logLine.Substring(startSentence);
        Sentence = Sentence.Trim();
        // combiner les deux
        string fullSentence = $"{Sentence} ({logLevel.ToLower()})";
        //Sentence + " " + "(" + logLevel.ToLower() + ")";
        return fullSentence;
    }
}
