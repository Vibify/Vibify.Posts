using Vibify.Posts.Presentation.Features.PostCommentImages.Models.Responses;

namespace Vibify.Posts.Presentation.Features.PostComments.Models.Responses;

public record PostCommentApiResponse(
	string Id,
	string CommentId,
	string UserId,
	string Content,
	string Summary,
	UserApiResponse? User,
	PostApiResponse? Post,
	ICollection<PostCommentImageApiResponse> PostCommentImages,
	bool IsLikedByCurrentUser,
	int LikeCount,
	DateTimeOffset CreatedAtUtc,
	DateTimeOffset UpdatedAtUtc);
