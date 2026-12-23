using Vibify.Posts.Domain.Features.PostCommentLikes.Utilities;

namespace Vibify.Posts.Domain.Features.PostCommentLikes.Exceptions;

public class PostCommentLikeAlreadyExistsException : ConflictException
{
	public PostCommentLikeAlreadyExistsException(PostCommentLikeId id)
		: base(PostCommentLikeExceptionErrorMessages.GetAlreadyExistsMessage(id))
	{
	}

	public PostCommentLikeAlreadyExistsException(PostCommentLikeId id, Exception exception)
		: base(PostCommentLikeExceptionErrorMessages.GetAlreadyExistsMessage(id), exception)
	{
	}
}
