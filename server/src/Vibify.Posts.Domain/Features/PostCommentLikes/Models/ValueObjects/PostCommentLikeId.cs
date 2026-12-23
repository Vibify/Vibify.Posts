namespace Vibify.Posts.Domain.Features.PostCommentLikes.Models.ValueObjects;

public record PostCommentLikeId(PostCommentId CommentId, UserId UserId) : IEntityId;
