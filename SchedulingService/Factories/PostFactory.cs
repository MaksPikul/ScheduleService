using SchedulingService.Dtos;
using SchedulingService.Models;

namespace SchedulingService.Factories;

public static class PostFactory
{
    public static Post CreatePost(PostUploadDto dto)
    {
        return new Post()
        {
            ResourceUrl = dto.ResourceUrl,
            ScheduledFor = dto.ScheduledFor,
            Title = dto.Title,
            Description = dto.Description,
            UserId = dto.UserId.ToString()
        }; 
    }
}