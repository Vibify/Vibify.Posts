using Vibify.Posts.Events.Features.PostComments;

namespace Vibify.Posts.Events.Features.PostCommentLikes;

public record PostCommentLikeEventRequest(
	string Id,
	string CommentId,
	string UserId,
	UserEventRequest User,
	PostCommentEventRequest PostComment,
	DateTimeOffset CreatedAtUtc);
