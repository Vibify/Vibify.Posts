using Vibify.Posts.Infrastructure.Features.PostCommentImages.Abstractions;
using Vibify.Posts.Infrastructure.Features.PostComments.Abstractions;
using Vibify.Posts.Infrastructure.Tests.Features.PostCommentImages.Utilities;
using Vibify.Posts.Tests.Features.PostCommentImages.Utilities;

namespace Vibify.Posts.Infrastructure.Tests.Unit.Features.PostCommentImages.Utilities;

public abstract class BasePostCommentImageInfrastructureCommandUnitTest : BasePostCommentImageCommandTest
{
	protected IPostCommentImageFluent Fluent { get; }

	protected IPostCommentImageCollection Collection { get; }

	protected IPostCommentCacheHandler CommentCacheHandler { get; }

	protected BasePostCommentImageInfrastructureCommandUnitTest()
	{
		Fluent = PostCommentImageInfrastructureMockFactory.CreateFluent();
		Collection = PostCommentImageInfrastructureMockFactory.CreateCollection();
		CommentCacheHandler = PostCommentInfrastructureMockFactory.CreateCacheHandler();
	}
}
