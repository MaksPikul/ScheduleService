using System.Security.Claims;
using SchedulingService.Dtos;
using SchedulingService.Models;

namespace SchedulingService.Services;

public interface IPostService
{
    Task<ScheduledPostsDto> GetScheduledPostsAsync(ClaimsPrincipal user, bool orderByDesc);
    Task<Post> StoreScheduledPosts(PostUploadDto dto);
    Task DeleteScheduledPosts(PostDeleteDto postDto);
}