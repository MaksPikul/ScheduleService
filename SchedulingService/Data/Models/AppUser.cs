using Microsoft.AspNetCore.Identity;

namespace SchedulingService.Models;

public class AppUser : IdentityUser
{
    public ICollection<Post> Posts { get; set; }
}