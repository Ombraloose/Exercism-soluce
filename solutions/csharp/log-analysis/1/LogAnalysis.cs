public static class LogAnalysis 
{
    public static string SubstringAfter(this string log, string end){
       int charPos = log.IndexOf(end) + end.Length;
       string finalText = log.Substring(charPos);
        return finalText;
        
    }

    public static string SubstringBetween(this string text , string par1 , string par2){
        int lengthOfPart1 = par1.Length;
        int lengthOfPar2 = par2.Length;
        int charPos = text.IndexOf(par1) + lengthOfPart1;
        int charPos2 = text.IndexOf(par2);
        string FinalText = text.Substring(charPos , charPos2 - charPos);
        return FinalText;
    }
    
    public static string Message (this string mess){
        int charPos = mess.IndexOf(" ") + 1;
        string finalMess = mess.Substring(charPos);
        return finalMess;
    }

    public static string LogLevel(this string error){
        int charPos1 = error.IndexOf("[") +1 ;
        int charPos2 = error.IndexOf("]") - 1;
        string finalError = error.Substring(charPos1 , charPos2);
        return finalError;
    }
}