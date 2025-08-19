using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchedulingService.Services;

namespace SchedulingService.Controllers;

[Route("api/posts")]
public class SchedulingController : Controller
{
    
    private readonly IPostService _postService;

    public SchedulingController(
        IPostService postService
    ) {
        _postService = postService;
    }
    
    // Graph QL endpoint?
    
    [Authorize]
    [HttpGet("fetch-scheduled")]
    public async Task<IActionResult> GetScheduledPosts(
        [FromQuery] bool orderByDesc = false // Initial fetch, client can then order
    )
    {
        var posts = await _postService.GetScheduledPostsAsync(User, orderByDesc);
        if (posts == null)
            BadRequest("UserId missing, Cannot reference posts");
        
        return Ok(posts);
    }
}