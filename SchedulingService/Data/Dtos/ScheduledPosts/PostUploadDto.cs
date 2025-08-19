namespace SchedulingService.Dtos;

public record PostUploadDto( // Event to be Consumed
    Guid UserId,
    string Title,
    string Description,
    DateTime ScheduledFor,
    Uri ResourceUrl
);