namespace BlogAPI.Domain.Entities;

public class Comment
{
    public Guid Id { get; set; }
    public Guid BlogPostId { get; set; }
    public string Author { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
