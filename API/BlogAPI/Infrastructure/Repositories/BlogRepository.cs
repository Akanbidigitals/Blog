using BlogAPI.Domain.Entities;
using BlogAPI.Domain.Interfaces;
using BlogAPI.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BlogAPI.Infrastructure.Repositories;

public class BlogRepository : IBlogRepository
{
    private readonly BlogDbContext _context;

    public BlogRepository(BlogDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<BlogPost>> GetAllAsync(string? searchTerm = null, string? tag = null)
    {
        var query = _context.BlogPosts.AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(p => p.Title.Contains(searchTerm) || p.Content.Contains(searchTerm));
        }

        if (!string.IsNullOrWhiteSpace(tag))
        {
            query = query.Where(p => p.Tags.Contains(tag));
        }

        return await query.ToListAsync();
    }

    public async Task<BlogPost?> GetByIdAsync(Guid id) => 
        await _context.BlogPosts.Include(p => p.Comments).FirstOrDefaultAsync(p => p.Id == id);

    public async Task<BlogPost?> GetBySlugAsync(string slug) => 
        await _context.BlogPosts.Include(p => p.Comments).FirstOrDefaultAsync(p => p.Slug == slug);

    public async Task AddAsync(BlogPost post)
    {
        await _context.BlogPosts.AddAsync(post);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(BlogPost post)
    {
        _context.BlogPosts.Update(post);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var post = await _context.BlogPosts.FindAsync(id);
        if (post != null)
        {
            _context.BlogPosts.Remove(post);
            await _context.SaveChangesAsync();
        }
    }

    public async Task AddCommentAsync(Comment comment)
    {
        await _context.Comments.AddAsync(comment);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Comment>> GetCommentsByPostIdAsync(Guid postId) => 
        await _context.Comments.Where(c => c.BlogPostId == postId).ToListAsync();
}
