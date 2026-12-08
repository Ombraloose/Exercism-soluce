using System.Text;

public static class Identifier
{
    public static string Clean(string identifier)
    {
        StringBuilder cleanString = new StringBuilder();
        bool isAfterDash = false;

        foreach (char car in identifier)
        {
            if (car == ' ')
            {
                cleanString.Append('_');
            }
            else if (char.IsControl(car))
            {
                cleanString.Append("CTRL");
            }
            else if (car == '-')
            {
                isAfterDash = true;
            }
            else if (car >= 'α' && car <= 'ω')
            {
                // on ignore les lettres grecques minuscules
            }
            else if (isAfterDash && char.IsLetter(car))
            {
                cleanString.Append(char.ToUpperInvariant(car));
                isAfterDash = false;
            }
            else if (char.IsLetter(car) || car == '_')
            {
                cleanString.Append(car);
            }
        }

        return cleanString.ToString();
    }
}