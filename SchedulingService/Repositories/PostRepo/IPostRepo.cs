using SchedulingService.Dtos;
using SchedulingService.Models;

namespace SchedulingService.Repositories;

public interface IPostRepo
{
    Task<ScheduledPostsDto> GetStoredPosts(string userId, bool orderByDesc);
    Task<Post> StorePostData(PostUploadDto postDto);
    Task DeleteStoredPost(PostDeleteDto postDto);
}