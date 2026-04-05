using BlogAPI.Domain.Entities;

namespace BlogAPI.Domain.Interfaces;

public interface IBlogRepository
{
    Task<IEnumerable<BlogPost>> GetAllAsync(string? searchTerm = null, string? tag = null);
    Task<BlogPost?> GetByIdAsync(Guid id);
    Task<BlogPost?> GetBySlugAsync(string slug);
    Task AddAsync(BlogPost post);
    Task UpdateAsync(BlogPost post);
    Task DeleteAsync(Guid id);
    
    Task AddCommentAsync(Comment comment);
    Task<IEnumerable<Comment>> GetCommentsByPostIdAsync(Guid postId);
}
