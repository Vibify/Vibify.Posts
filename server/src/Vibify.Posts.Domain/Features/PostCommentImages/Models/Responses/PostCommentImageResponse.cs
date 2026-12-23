using Vibify.Posts.Domain.Features.PostCommentImages.Models.ValueObjects;

namespace Vibify.Posts.Domain.Features.PostCommentImages.Models.Responses;

public record PostCommentImageResponse(
	PostCommentImageId Id,
	Url Url,
	DateTimeOffset CreatedAtUtc) : IEntityResponse;
