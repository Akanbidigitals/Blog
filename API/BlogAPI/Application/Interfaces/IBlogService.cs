using BlogAPI.Application.DTOs;

namespace BlogAPI.Application.Interfaces;

public interface IBlogService
{
    Task<IEnumerable<BlogPostDto>> GetPostsAsync(string? searchTerm = null, string? tag = null);
    Task<BlogPostDto?> GetPostByIdAsync(Guid id);
    Task<BlogPostDto?> GetPostBySlugAsync(string slug);
    Task<BlogPostDto> CreatePostAsync(CreatePostRequest request);
    Task<bool> UpdatePostAsync(Guid id, UpdatePostRequest request);
    Task<bool> DeletePostAsync(Guid id);
    
    Task<CommentDto> AddCommentAsync(Guid postId, CreateCommentRequest request);
    Task<IEnumerable<CommentDto>> GetCommentsAsync(Guid postId);
}
