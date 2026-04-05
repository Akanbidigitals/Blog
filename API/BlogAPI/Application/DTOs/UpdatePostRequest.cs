namespace BlogAPI.Application.DTOs;

public record UpdatePostRequest(
    string Title,
    string Content,
    List<string> Tags);
