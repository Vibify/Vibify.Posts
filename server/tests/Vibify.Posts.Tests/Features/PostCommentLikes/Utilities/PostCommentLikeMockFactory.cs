using Vibify.Posts.Domain.Features.PostCommentLikes.Abstractions;
using Vibify.Posts.Domain.Features.PostCommentLikes.Helpers;

namespace Vibify.Posts.Tests.Features.PostCommentLikes.Utilities;

public static class PostCommentLikeMockFactory
{
	public static IPostCommentLikeIncludeBuilderFactory CreateIncludeBuilderFactory()
	{
		return new PostCommentLikeIncludeBuilderFactory(new PostCommentLikeIncludeDescriptorFactory());
	}
}
