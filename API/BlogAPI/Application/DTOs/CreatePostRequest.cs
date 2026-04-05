namespace BlogAPI.Application.DTOs;

public record CreatePostRequest(
    string Title,
    string Content,
    List<string> Tags);
