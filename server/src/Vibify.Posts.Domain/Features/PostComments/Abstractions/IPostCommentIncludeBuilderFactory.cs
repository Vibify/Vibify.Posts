using Vibify.Posts.Domain.Features.PostComments.Helpers;

namespace Vibify.Posts.Domain.Features.PostComments.Abstractions;

public interface IPostCommentIncludeBuilderFactory
{
	public PostCommentIncludeBuilder Create();
}
