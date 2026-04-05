namespace BlogAPI.Domain.ValueObjects;

public static class Slug
{
    public static string Create(string title)
    {
        if (string.IsNullOrWhiteSpace(title)) return string.Empty;
        
        return title.ToLowerInvariant()
            .Replace(" ", "-")
            .Replace(".", "")
            .Trim();
    }
}
