using community_api.Models;
using Microsoft.EntityFrameworkCore;

namespace community_api.Data;

public class CommunityContext : DbContext
{
    public CommunityContext(DbContextOptions<CommunityContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Post> Posts { get; set; }
    public DbSet<Comment> Comments { get; set; }
}
