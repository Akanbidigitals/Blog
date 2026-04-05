using BlogAPI.Application.DTOs;
using BlogAPI.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BlogAPI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BlogController : ControllerBase
{
    private readonly IBlogService _blogService;

    public BlogController(IBlogService blogService)
    {
        _blogService = blogService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BlogPostDto>>> GetPosts([FromQuery] string? searchTerm, [FromQuery] string? tag)
    {
        var posts = await _blogService.GetPostsAsync(searchTerm, tag);
        return Ok(posts);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BlogPostDto>> GetPost(Guid id)
    {
        var post = await _blogService.GetPostByIdAsync(id);
        return post == null ? NotFound() : Ok(post);
    }

    [HttpGet("slug/{slug}")]
    public async Task<ActionResult<BlogPostDto>> GetPostBySlug(string slug)
    {
        var post = await _blogService.GetPostBySlugAsync(slug);
        return post == null ? NotFound() : Ok(post);
    }

    [HttpPost]
    public async Task<ActionResult<BlogPostDto>> CreatePost(CreatePostRequest request)
    {
        var post = await _blogService.CreatePostAsync(request);
        return CreatedAtAction(nameof(GetPost), new { id = post.Id }, post);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdatePost(Guid id, UpdatePostRequest request)
    {
        var result = await _blogService.UpdatePostAsync(id, request);
        return result ? NoContent() : NotFound();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeletePost(Guid id)
    {
        var result = await _blogService.DeletePostAsync(id);
        return result ? NoContent() : NotFound();
    }

    [HttpPost("{postId:guid}/comments")]
    public async Task<ActionResult<CommentDto>> AddComment(Guid postId, CreateCommentRequest request)
    {
        var comment = await _blogService.AddCommentAsync(postId, request);
        return Ok(comment);
    }

    [HttpGet("{postId:guid}/comments")]
    public async Task<ActionResult<IEnumerable<CommentDto>>> GetComments(Guid postId)
    {
        var comments = await _blogService.GetCommentsAsync(postId);
        return Ok(comments);
    }
}
