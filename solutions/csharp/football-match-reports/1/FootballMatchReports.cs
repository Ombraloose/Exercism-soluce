public static class PlayAnalyzer
{
    public static string AnalyzeOnField(int shirtNum)
    {
        string poste = "";
        if (shirtNum == 0 || shirtNum > 11 ){
            return "UNKNOWN";
        }
        switch (shirtNum) {
            case 1:
                poste = "goalie";
                break;

            case 2: 
                poste = "left back";
                break;

            case 3:
                poste = "center back";
                break;

            case 4:
                poste = "center back";
                break;

            case 5:
                poste = "right back";
                break;

            case 6:
                poste = "midfielder";
                break;

            case 7:
                poste = "midfielder";
                break;

            case 8:
                poste = "midfielder";
                break;

            case 9:
                poste = "left wing";
                break;

            case 10:
                poste = "striker";
                break;

            case 11:
                poste = "right wing";
                break;
        }
        return poste;
    }

    public static string AnalyzeOffField(object report)
    {
        switch (report){
            case int supporters:
                return $"There are {supporters} supporters at the match.";

            case string annonce:
                return annonce;

            case Injury injury:
                return $"Oh no! {injury.GetDescription()} Medics are on the field.";
                
            case Incident incident:
                return incident.GetDescription();

            case Manager manager:
                if (manager.Club != null){
                    return $"{manager.Name} ({manager.Club})";
                }
                return manager.Name;

            default:
                return "";
        }
    }
}
