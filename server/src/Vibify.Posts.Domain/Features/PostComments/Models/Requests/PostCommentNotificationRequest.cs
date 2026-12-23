using Vibify.Posts.Domain.Features.PostCommentImages.Models.Requests;

namespace Vibify.Posts.Domain.Features.PostComments.Models.Requests;

public record PostCommentNotificationRequest(
	string Id,
	string CommentId,
	string UserId,
	string Content,
	string Summary,
	UserNotificationRequest User,
	PostNotificationRequest Post,
	ICollection<PostCommentImageNotificationRequest> PostCommentImages,
	DateTimeOffset CreatedAtUtc,
	DateTimeOffset UpdatedAtUtc);
