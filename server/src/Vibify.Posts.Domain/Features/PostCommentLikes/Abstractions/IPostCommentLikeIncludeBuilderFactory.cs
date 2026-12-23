using Vibify.Posts.Domain.Features.PostCommentLikes.Helpers;

namespace Vibify.Posts.Domain.Features.PostCommentLikes.Abstractions;

public interface IPostCommentLikeIncludeBuilderFactory
{
	public PostCommentLikeIncludeBuilder Create();
}
