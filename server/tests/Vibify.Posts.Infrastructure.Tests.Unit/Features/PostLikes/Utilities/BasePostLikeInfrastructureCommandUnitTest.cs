using Vibify.Posts.Domain.Features.PostLikes.Abstractions;
using Vibify.Posts.Infrastructure.Features.PostLikes.Abstractions;
using Vibify.Posts.Infrastructure.Features.Posts.Abstractions;
using Vibify.Posts.Tests.Features.PostLikes.Utilities;

namespace Vibify.Posts.Infrastructure.Tests.Unit.Features.PostLikes.Utilities;

public abstract class BasePostLikeInfrastructureCommandUnitTest : BasePostLikeCommandTest
{
	protected IPostLikeFluent Fluent { get; }

	protected IPostLikeCollection Collection { get; }

	protected IPostCacheHandler CacheHandler { get; }

	protected IPostLikeIncludeBuilderFactory IncludeBuilderFactory { get; }

	protected BasePostLikeInfrastructureCommandUnitTest()
	{
		Fluent = PostLikeInfrastructureMockFactory.CreateFluent();
		Collection = PostLikeInfrastructureMockFactory.CreateCollection();
		CacheHandler = PostInfrastructureMockFactory.CreateCacheHandler();
		IncludeBuilderFactory = PostLikeMockFactory.CreateIncludeBuilderFactory();
	}
}
