using System.Security.Claims;
using SchedulingService.Dtos;
using SchedulingService.Models;
using SchedulingService.Repositories;

namespace SchedulingService.Services;

public class PostService : IPostService
{
    public readonly IPostRepo _postRepo;
    
    public PostService(
        IPostRepo postRepo
    ) {
        _postRepo = postRepo;
    }

    public async Task<ScheduledPostsDto?> GetScheduledPostsAsync(ClaimsPrincipal user, bool orderByDesc )
    {
        var userId = user.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
        
        var posts = await _postRepo.GetStoredPosts(userId, orderByDesc);

        return posts;
    }
    
    // Consumes A queue, 
    public async Task<Post> StoreScheduledPosts(PostUploadDto postDto)
    {
        var post = await _postRepo.StorePostData(postDto);

        return post;
    }
    
    public Task DeleteScheduledPosts(PostDeleteDto postDto)
    {
        return Task.CompletedTask;
    }
}