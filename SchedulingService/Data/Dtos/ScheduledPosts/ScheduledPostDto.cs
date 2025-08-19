namespace SchedulingService.Dtos;

// Scheduled Post different to Posted Post (latter will have likes and Comments)
public record ScheduledPostDto(
    string Id,
    string Title,
    string Description,
    string Url
);