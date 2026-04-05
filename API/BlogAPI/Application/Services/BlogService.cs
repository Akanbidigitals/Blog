using BlogAPI.Application.DTOs;
using BlogAPI.Application.Interfaces;
using BlogAPI.Application.Mappers;
using BlogAPI.Domain.Interfaces;
using BlogAPI.Domain.ValueObjects;

namespace BlogAPI.Application.Services;

public class BlogService : IBlogService
{
    private readonly IBlogRepository _repository;

    public BlogService(IBlogRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<BlogPostDto>> GetPostsAsync(string? searchTerm = null, string? tag = null)
    {
        var posts = await _repository.GetAllAsync(searchTerm, tag);
        return posts.Select(p => p.ToDto());
    }

    public async Task<BlogPostDto?> GetPostByIdAsync(Guid id)
    {
        var post = await _repository.GetByIdAsync(id);
        return post?.ToDto();
    }

    public async Task<BlogPostDto?> GetPostBySlugAsync(string slug)
    {
        var post = await _repository.GetBySlugAsync(slug);
        return post?.ToDto();
    }

    public async Task<BlogPostDto> CreatePostAsync(CreatePostRequest request)
    {
        var post = request.ToEntity();
        await _repository.AddAsync(post);
        return post.ToDto();
    }

    public async Task<bool> UpdatePostAsync(Guid id, UpdatePostRequest request)
    {
        var post = await _repository.GetByIdAsync(id);
        if (post == null) return false;

        post.Title = request.Title;
        post.Content = request.Content;
        post.Tags = request.Tags;
        post.Slug = Slug.Create(request.Title);
        post.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(post);
        return true;
    }

    public async Task<bool> DeletePostAsync(Guid id)
    {
        var post = await _repository.GetByIdAsync(id);
        if (post == null) return false;

        await _repository.DeleteAsync(id);
        return true;
    }

    public async Task<CommentDto> AddCommentAsync(Guid postId, CreateCommentRequest request)
    {
        var comment = request.ToEntity(postId);
        await _repository.AddCommentAsync(comment);
        return comment.ToDto();
    }

    public async Task<IEnumerable<CommentDto>> GetCommentsAsync(Guid postId)
    {
        var comments = await _repository.GetCommentsByPostIdAsync(postId);
        return comments.Select(c => c.ToDto());
    }
}
