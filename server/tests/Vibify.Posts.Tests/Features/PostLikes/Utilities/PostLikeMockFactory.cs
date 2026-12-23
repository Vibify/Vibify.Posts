using Vibify.Posts.Domain.Features.PostLikes.Abstractions;
using Vibify.Posts.Domain.Features.PostLikes.Helpers;

namespace Vibify.Posts.Tests.Features.PostLikes.Utilities;

public static class PostLikeMockFactory
{
	public static IPostLikeIncludeBuilderFactory CreateIncludeBuilderFactory()
	{
		return new PostLikeIncludeBuilderFactory(new PostLikeIncludeDescriptorFactory());
	}
}
