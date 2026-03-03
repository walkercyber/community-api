using community_api.Data;
using Microsoft.AspNetCore.Mvc;

namespace community_api.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoryController : ControllerBase
{
    private readonly CommunityContext _context;

    public CategoryController(CommunityContext context)
    {
        _context = context;
    }

    // GET /api/categories
    [HttpGet]
    public IActionResult GetAll()
    {
        var categories = _context.Categories
            .Select(c => new { c.CategoryId, c.Name })
            .ToList();
        return Ok(categories);
    }
}
