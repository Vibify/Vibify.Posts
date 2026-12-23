using Vibify.Posts.Domain.Features.PostImages.Models.Responses;

namespace Vibify.Posts.Domain.Features.Posts.Models.Responses;

public record PostResponse(
	PostId Id,
	UserId UserId,
	string Title,
	string Content,
	Summary Summary,
	UserResponse? User,
	ICollection<PostImageResponse> PostImages,
	bool IsLikedByCurrentUser,
	int LikeCount,
	int CommentCount,
	DateTimeOffset CreatedAtUtc,
	DateTimeOffset UpdatedAtUtc) : IEntityResponse;
