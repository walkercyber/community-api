using community_api.Data;
using community_api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace community_api.Controllers;

[ApiController]
[Route("api/comments")]
public class CommentController : ControllerBase
{
    private readonly CommunityContext _context;

    public CommentController(CommunityContext context)
    {
        _context = context;
    }

    // POST /api/comments
    [HttpPost]
    public IActionResult Create([FromBody] CreateCommentRequest req)
    {
        var user = _context.Users.Find(req.UserId);
        if (user == null) return BadRequest("User not found.");

        var post = _context.Posts.Find(req.PostId);
        if (post == null) return BadRequest("Post not found.");

        if (post.UserId == req.UserId)
            return BadRequest("You cannot comment on your own post.");

        var comment = new Comment
        {
            Text = req.Text,
            PostId = req.PostId,
            UserId = req.UserId
        };
        _context.Comments.Add(comment);
        _context.SaveChanges();
        return Ok(new { comment.CommentId, comment.Text });
    }

    // GET /api/comments/post/{postId}
    [HttpGet("post/{postId}")]
    public IActionResult GetByPost(int postId)
    {
        var comments = _context.Comments
            .Include(c => c.User)
            .Where(c => c.PostId == postId)
            .Select(c => new
            {
                c.CommentId,
                c.Text,
                c.CreatedAt,
                Author = c.User!.Username
            })
            .ToList();

        return Ok(comments);
    }
}

public record CreateCommentRequest(string Text, int PostId, int UserId);
