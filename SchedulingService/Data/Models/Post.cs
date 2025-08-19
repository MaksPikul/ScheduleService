using System.ComponentModel.DataAnnotations;
using SchedulingService.Data.Enums;

namespace SchedulingService.Models;

public class Post
{
    // Better Performance than String only 16 bytes compared to 36-72
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; }
    public string Description { get; set; }
    public Uri ResourceUrl { get; set; }
    
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    
    public DateTime UpdatedOn { get; set; } = DateTime.UtcNow;
    public DateTime ScheduledFor { get; set; }
    public PostStatus Status { get; set; } = PostStatus.Scheduled; // default
    public string UserId { get; set; }
    public AppUser User { get; set; } = null!;
}