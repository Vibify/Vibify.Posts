using Vibify.Posts.Infrastructure.Features.PostImages.Abstractions;
using Vibify.Posts.Infrastructure.Features.Posts.Abstractions;
using Vibify.Posts.Infrastructure.Tests.Features.PostImages.Utilities;
using Vibify.Posts.Tests.Features.PostImages.Utilities;

namespace Vibify.Posts.Infrastructure.Tests.Unit.Features.PostImages.Utilities;

public abstract class BasePostImageInfrastructureCommandUnitTest : BasePostImageCommandTest
{
	protected IPostImageFluent Fluent { get; }

	protected IPostCacheHandler CacheHandler { get; }

	protected IPostImageCollection Collection { get; }

	protected BasePostImageInfrastructureCommandUnitTest()
	{
		Fluent = PostImageInfrastructureMockFactory.CreateFluent();
		CacheHandler = PostInfrastructureMockFactory.CreateCacheHandler();
		Collection = PostImageInfrastructureMockFactory.CreateCollection();
	}
}
