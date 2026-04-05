using BlogAPI.Application.DTOs;
using BlogAPI.Domain.Entities;
using BlogAPI.Domain.ValueObjects;

namespace BlogAPI.Application.Mappers;

public static class BlogMapper
{
    public static BlogPostDto ToDto(this BlogPost post) =>
        new(post.Id, post.Title, post.Content, post.Slug, post.CreatedAt, post.UpdatedAt, post.Tags);

    public static BlogPost ToEntity(this CreatePostRequest request) =>
        new()
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Content = request.Content,
            Slug = Slug.Create(request.Title),
            Tags = request.Tags,
            CreatedAt = DateTime.UtcNow
        };

    public static CommentDto ToDto(this Comment comment) =>
        new(comment.Id, comment.Author, comment.Content, comment.CreatedAt);

    public static Comment ToEntity(this CreateCommentRequest request, Guid postId) =>
        new()
        {
            Id = Guid.NewGuid(),
            BlogPostId = postId,
            Author = request.Author,
            Content = request.Content,
            CreatedAt = DateTime.UtcNow
        };
}
