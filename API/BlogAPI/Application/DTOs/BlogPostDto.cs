namespace BlogAPI.Application.DTOs;

public record BlogPostDto(
    Guid Id,
    string Title,
    string Content,
    string Slug,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    List<string> Tags);
