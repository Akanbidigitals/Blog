namespace BlogAPI.Application.DTOs;

public record CreateCommentRequest(
    string Author,
    string Content);
