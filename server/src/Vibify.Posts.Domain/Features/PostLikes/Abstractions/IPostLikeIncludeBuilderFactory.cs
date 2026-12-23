using Vibify.Posts.Domain.Features.PostLikes.Helpers;

namespace Vibify.Posts.Domain.Features.PostLikes.Abstractions;

public interface IPostLikeIncludeBuilderFactory
{
	public PostLikeIncludeBuilder Create();
}
