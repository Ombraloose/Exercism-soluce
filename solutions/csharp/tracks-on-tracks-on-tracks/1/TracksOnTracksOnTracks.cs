public static class Languages
{
    public static List<string> NewList()
    {
        List<string> languageList = new List<string>();
        return languageList;
    }

    public static List<string> GetExistingLanguages()
    {
        List<string> ExistingLanguage = new List<string>();
        ExistingLanguage.Add("C#");
        ExistingLanguage.Add("Clojure");
        ExistingLanguage.Add("Elm");
        return ExistingLanguage;
    }

    public static List<string> AddLanguage(List<string> languages, string language)
    {
        languages.Add(language);
        return languages;
    }

    public static int CountLanguages(List<string> languages)
    {
        int totalLanguage = languages.Count();
        return totalLanguage;
    }

    public static bool HasLanguage(List<string> languages, string language)
    {
        if (languages.Contains(language)) {
            return true;
        }else {
            return false;
        }
    }

    public static List<string> ReverseList(List<string> languages)
    {
        languages.Reverse();
        return languages;
    }

    public static bool IsExciting(List<string> languages)
    {
        if (languages.Count() == 0){
            return false;
        }
        else if (languages[0] == "C#" || languages.Count() >= 2 && languages[1] == "C#" && languages.Count() <= 3){
            return true;
        }
        else {
            return false;
        }
    }

    public static List<string> RemoveLanguage(List<string> languages, string language)
    {
        languages.Remove(language);
        return languages;
    }

    public static bool IsUnique(List<string> languages)
    {
        if (languages.Distinct().Count() == languages.Count()){
            return true;
        }else {
            return false;
        }
    }
}
