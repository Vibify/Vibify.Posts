using Vibify.Posts.Domain.Features.PostCommentImages.Models.Responses;

namespace Vibify.Posts.Domain.Features.PostComments.Models.Responses;

public record PostCommentResponse(
		PostCommentId Id,
		UserId UserId,
		string Content,
		Summary Summary,
		UserResponse? User,
		PostResponse? Post,
		ICollection<PostCommentImageResponse> PostCommentImages,
		bool IsLikedByCurrentUser,
		int LikeCount,
		DateTimeOffset CreatedAtUtc,
		DateTimeOffset UpdatedAtUtc) : IEntityResponse;
