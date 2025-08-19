using Microsoft.EntityFrameworkCore;
using SchedulingService.Models;
using SchedulingService.Data;
using SchedulingService.Data.Enums;
using SchedulingService.Dtos;
using SchedulingService.Factories;

namespace SchedulingService.Repositories;

public class PostRepo : IPostRepo
{
    private readonly AppDbContext _context;
    
    public PostRepo(
        AppDbContext context 
    ) {
       _context = context; 
    }
    
    // SELECT ... FROM posts p JOIN AspNetCore.Users u on p.UserId = u.Id WHERE p.UserId = {userIDd} ORDER BY ASC p.ScheduledFor
    public async Task<ScheduledPostsDto> GetStoredPosts(string userId, bool orderByDesc)
    {
        var query = _context.Posts
            .Where(p => 
                p.UserId == userId &&
                p.Status != PostStatus.Scheduled
            );
        
        query = orderByDesc ? 
            query.OrderByDescending(p => p.ScheduledFor) : 
            query.OrderBy(p => p.ScheduledFor);
        
        var posts = await query
            .Select(p =>
                new ScheduledPostDto(
                    p.Id.ToString(), p.Title, p.Description, p.ResourceUrl.ToString()
                )
            )
            .ToListAsync();
        
        return new ScheduledPostsDto( posts );
    }

    // Must return a deletion result, although
    // need to try find and remove 
    public async Task DeleteStoredPost(PostDeleteDto postDto)
    {
        // Marks content as "deleted", background job to remove rows from SQL
        await _context.Posts
            .Where(p => p.Id == postDto.PostId)
            .ExecuteUpdateAsync(e => 
                e.SetProperty(p => p.Status, PostStatus.Deleted)
            );
    }

    public async Task<Post> StorePostData(PostUploadDto dto)
    {
        var newPost =  PostFactory.CreatePost(dto);
        
        await _context.Posts.AddAsync(newPost);
        await _context.SaveChangesAsync();

        return newPost;
    }
}