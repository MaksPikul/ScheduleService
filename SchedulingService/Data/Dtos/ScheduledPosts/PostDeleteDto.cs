namespace SchedulingService.Dtos;

public record PostDeleteDto(
    Guid PostId,    
    Guid UserId
);