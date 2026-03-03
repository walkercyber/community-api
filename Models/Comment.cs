namespace community_api.Models;

public class Comment
{
    public int CommentId { get; set; }
    public string Text { get; set; } = string.Empty;
    public int PostId { get; set; }
    public Post? Post { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
