static class Badge
{
    public static string Print(int? id, string name, string? department)
    {
        string Owner = department ?? "OWNER";
        if (id != null && department != null)
        {
            return $"[{id}] - {name} - {department.ToUpper()}";
        }
        else if (id == null && department != null)
        {
            return $"{name} - {department.ToUpper()}";
        }
        else if (id != null && department == null){
            return $"[{id}] - {name} - {Owner}";
        }
        else if (id == null && department == null)
        {
            return $"{name} - {Owner}";
        }
        else
        {
            return null;
        }
       
    }
}
