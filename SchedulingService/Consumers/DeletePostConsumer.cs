using MassTransit;
using SchedulingService.Dtos;
using SchedulingService.Services;

namespace SchedulingService.Consumers;

public class DeletePostConsumer :IConsumer<PostDeleteDto>
{
    private readonly IPostService _postService;
    
    public DeletePostConsumer(  
        IPostService postService
    ) {
        _postService =  postService;
    }
    
    public async Task Consume(ConsumeContext<PostDeleteDto> context)
    {
        var message = context.Message;
        await _postService.DeleteScheduledPosts(message);
    }
}