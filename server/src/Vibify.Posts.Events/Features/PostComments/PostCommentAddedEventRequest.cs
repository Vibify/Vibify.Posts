namespace Vibify.Posts.Events.Features.PostComments;

public record PostCommentAddedEventRequest(PostCommentEventRequest PostComment)
	: IEventRequest;
