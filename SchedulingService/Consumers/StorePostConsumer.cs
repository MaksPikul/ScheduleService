using MassTransit;
using SchedulingService.Dtos;
using SchedulingService.Services;

namespace SchedulingService.Consumers;

public class StorePostConsumer : IConsumer<PostUploadDto>
{
    
    private readonly IPostService _postService;
    
    public StorePostConsumer(  
        IPostService postService
    ) {
        _postService =  postService;
    }

    public async Task Consume(ConsumeContext<PostUploadDto> context)
    {
        var message = context.Message;
        
        var createdPost = await _postService.StoreScheduledPosts(message);
        
        Uri notificationServiceUrl = new Uri("queue:post-service");
        var scheduledFor = message.ScheduledFor;
        
        // takes from SQL the resource URL and meta data, form post and send to provider
        var x = await context.ScheduleSend(
            notificationServiceUrl,
            scheduledFor, 
            new PostToProviderDto(createdPost.Id)
        );
        
        // I can either, save token Id in SQL, to be able to delete from Bucket, SQL & Queue,
        // OR I can delete from S3, Then upon event consumption, check if item exists in Bucket,
        //    If doesn't exist, dont post, post otherwise
        
        // method 1 = 2 calls to sql save data, upon delete, 3 calls to delete from 3 stores
        // method 2 = 1 call to sql save data, upon delete, 2 calls to delete from bucket & SQL
        
        // in method 2, in case of allowing to store deleted to return, the event will remain in queue,
        // not needing to queue up again
    }
}