namespace Vibify.Posts.Events.Features.PostComments;

public record PostCommentUpdatedEventRequest(PostCommentEventRequest PostComment)
	: IEventRequest;
