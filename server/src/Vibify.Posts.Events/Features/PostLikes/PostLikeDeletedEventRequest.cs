namespace Vibify.Posts.Events.Features.PostLikes;

public record PostLikeDeletedEventRequest(PostLikeEventRequest PostLike)
	: IEventRequest;
