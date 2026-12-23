using Vibify.Posts.Events.Features.Posts;

namespace Vibify.Posts.Events.Features.PostLikes;

public record PostLikeEventRequest(
		string Id,
		string UserId,
		UserEventRequest User,
		PostEventRequest Post,
		DateTimeOffset CreatedAtUtc);
