namespace Vibify.Posts.Events.Features.PostLikes;

public record PostLikeAddedEventRequest(PostLikeEventRequest PostLike)
	: IEventRequest;
