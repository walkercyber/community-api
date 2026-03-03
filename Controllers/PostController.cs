using community_api.Data;
using community_api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace community_api.Controllers;

[ApiController]
[Route("api/posts")]
public class PostController : ControllerBase
{
    private readonly CommunityContext _context;

    public PostController(CommunityContext context)
    {
        _context = context;
    }

    // GET /api/posts?title=&categoryId=
    [HttpGet]
    public IActionResult GetAll([FromQuery] string? title, [FromQuery] int? categoryId)
    {
        var query = _context.Posts
            .Include(p => p.User)
            .Include(p => p.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(title))
            query = query.Where(p => p.Title.Contains(title));

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);

        var posts = query.Select(p => new
        {
            p.PostId,
            p.Title,
            p.Text,
            p.CreatedAt,
            Author = p.User!.Username,
            Category = p.Category!.Name
        }).ToList();

        return Ok(posts);
    }

    // GET /api/posts/{id}
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var post = _context.Posts
            .Include(p => p.User)
            .Include(p => p.Category)
            .Include(p => p.Comments).ThenInclude(c => c.User)
            .FirstOrDefault(p => p.PostId == id);

        if (post == null) return NotFound();

        return Ok(new
        {
            post.PostId,
            post.Title,
            post.Text,
            post.CreatedAt,
            Author = post.User!.Username,
            Category = post.Category!.Name,
            Comments = post.Comments.Select(c => new
            {
                c.CommentId,
                c.Text,
                c.CreatedAt,
                Author = c.User!.Username
            })
        });
    }

    // POST /api/posts
    [HttpPost]
    public IActionResult Create([FromBody] CreatePostRequest req)
    {
        if (!_context.Users.Any(u => u.UserId == req.UserId))
            return BadRequest("User not found.");

        if (!_context.Categories.Any(c => c.CategoryId == req.CategoryId))
            return BadRequest("Category not found.");

        var post = new Post
        {
            Title = req.Title,
            Text = req.Text,
            CategoryId = req.CategoryId,
            UserId = req.UserId
        };
        _context.Posts.Add(post);
        _context.SaveChanges();
        return Ok(new { post.PostId, post.Title });
    }

    // PUT /api/posts/{id}
    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] UpdatePostRequest req)
    {
        var post = _context.Posts.Find(id);
        if (post == null) return NotFound();

        if (post.UserId != req.UserId)
            return Forbid();

        if (!string.IsNullOrWhiteSpace(req.Title)) post.Title = req.Title;
        if (!string.IsNullOrWhiteSpace(req.Text)) post.Text = req.Text;
        if (req.CategoryId.HasValue) post.CategoryId = req.CategoryId.Value;

        _context.SaveChanges();
        return Ok(new { post.PostId, post.Title });
    }

    // DELETE /api/posts/{id}?userId=
    [HttpDelete("{id}")]
    public IActionResult Delete(int id, [FromQuery] int userId)
    {
        var post = _context.Posts.Find(id);
        if (post == null) return NotFound();

        if (post.UserId != userId)
            return Forbid();

        _context.Posts.Remove(post);
        _context.SaveChanges();
        return NoContent();
    }
}

public record CreatePostRequest(string Title, string Text, int CategoryId, int UserId);
public record UpdatePostRequest(string? Title, string? Text, int? CategoryId, int UserId);
