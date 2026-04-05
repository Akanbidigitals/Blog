namespace BlogAPI.Application.DTOs;

public record CommentDto(
    Guid Id,
    string Author,
    string Content,
    DateTime CreatedAt);
