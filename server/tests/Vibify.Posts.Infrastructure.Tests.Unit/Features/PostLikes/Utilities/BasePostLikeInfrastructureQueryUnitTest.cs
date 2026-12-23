using Vibify.Posts.Domain.Features.PostLikes.Abstractions;
using Vibify.Posts.Infrastructure.Features.PostLikes.Abstractions;
using Vibify.Posts.Tests.Features.PostLikes.Utilities;

namespace Vibify.Posts.Infrastructure.Tests.Unit.Features.PostLikes.Utilities;

public abstract class BasePostLikeInfrastructureQueryUnitTest : BasePostLikeQueryTest
{
	protected IPostLikeFluent Fluent { get; }

	protected IPostLikeCollection Collection { get; }

	protected IPostLikeResponseFluent ResponseFluent { get; }

	protected IPostLikeCacheHandler LikeCacheHandler { get; }

	protected IPostIncludeBuilderFactory IncludeBuilderFactory { get; }

	protected IPostLikeIncludeBuilderFactory LikeIncludeBuilderFactory { get; }

	protected BasePostLikeInfrastructureQueryUnitTest()
	{
		Fluent = PostLikeInfrastructureMockFactory.CreateFluent();
		Collection = PostLikeInfrastructureMockFactory.CreateCollection();
		ResponseFluent = PostLikeInfrastructureMockFactory.CreateResponseFluent();
		LikeCacheHandler = PostLikeInfrastructureMockFactory.CreateCacheHandler();
		IncludeBuilderFactory = PostMockFactory.CreateIncludeBuilderFactory();
		LikeIncludeBuilderFactory = PostLikeMockFactory.CreateIncludeBuilderFactory();
	}
}
