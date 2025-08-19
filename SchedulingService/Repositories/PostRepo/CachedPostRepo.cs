using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using SchedulingService.Dtos;
using SchedulingService.Models;

namespace SchedulingService.Repositories;

public class CachedPostRepo : IPostRepo
{
    private readonly IPostRepo _postRepo;
    private readonly IDistributedCache _cache;
    private readonly ILogger<CachedPostRepo> _logger;
    
    public CachedPostRepo(
        IPostRepo postRepo,
        IDistributedCache distributedCache,
        ILogger<CachedPostRepo> logger
    ) {
        _postRepo = postRepo;
        _cache = distributedCache;
        _logger = logger;
    }

    // this method does read-through, will need a write through in a StoreMetaData service to keep consistent
    public async Task<ScheduledPostsDto> GetStoredPosts(string userId, bool orderByDesc)
    {
        var key = CreateKey(userId);
        
        var cachedJsonString = await _cache.GetStringAsync(key);
        if (string.IsNullOrEmpty(cachedJsonString))
        {
            var posts = await _postRepo.GetStoredPosts(userId, orderByDesc);
            
            var serializedPosts = JsonSerializer.Serialize(posts);
            await _cache.SetStringAsync(key, serializedPosts); // If Caching fails, Its Ok, will simply query DB

            return posts;
        }

        var scheduledPosts = JsonSerializer.Deserialize<ScheduledPostsDto>(cachedJsonString);
        if (scheduledPosts == null)
        {
            _logger.LogError("CachedPostRepo.GetPosts - JsonSerializer.Deserialize returned null");
            throw new NullReferenceException("Faulty deserialisation of ScheduledPostsDto"); // Server Error
        }

        return scheduledPosts;
    }

    public async Task<Post> StorePostData(PostUploadDto postDto)
    {
        await InvalidateCache(postDto.UserId.ToString());
        return await _postRepo.StorePostData(postDto);
    }

    public async Task DeleteStoredPost(PostDeleteDto postDto)
    {
        await InvalidateCache(postDto.UserId.ToString());
        await  _postRepo.DeleteStoredPost(postDto);
    }

    private async Task InvalidateCache(string userId)
    {
        var key = CreateKey(userId);
        await _cache.RemoveAsync(key); // Invalidate cache due to state inconsistencies 
    }

    private string CreateKey(string userId)
    {
        return $"{userId}_posts";    
    }
    
}