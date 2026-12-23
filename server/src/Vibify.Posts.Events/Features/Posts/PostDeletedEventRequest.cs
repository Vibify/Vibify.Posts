namespace Vibify.Posts.Events.Features.Posts;

public record PostDeletedEventRequest(PostEventRequest Post) : IEventRequest;
