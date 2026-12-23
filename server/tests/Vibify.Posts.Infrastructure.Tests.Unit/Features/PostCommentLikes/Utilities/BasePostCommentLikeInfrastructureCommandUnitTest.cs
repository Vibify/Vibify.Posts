using Vibify.Posts.Domain.Features.PostCommentLikes.Abstractions;
using Vibify.Posts.Infrastructure.Features.PostCommentLikes.Abstractions;
using Vibify.Posts.Infrastructure.Features.PostComments.Abstractions;
using Vibify.Posts.Tests.Features.PostCommentLikes.Utilities;

namespace Vibify.Posts.Infrastructure.Tests.Unit.Features.PostCommentLikes.Utilities;

public abstract class BasePostCommentLikeInfrastructureCommandUnitTest : BasePostCommentLikeCommandTest
{
	protected IPostCommentLikeFluent Fluent { get; }

	protected IPostCommentLikeCollection Collection { get; }

	protected IPostCommentCacheHandler CommentCacheHandler { get; }

	protected IPostCommentLikeIncludeBuilderFactory IncludeBuilderFactory { get; }

	protected BasePostCommentLikeInfrastructureCommandUnitTest()
	{
		Fluent = PostCommentLikeInfrastructureMockFactory.CreateFluent();
		Collection = PostCommentLikeInfrastructureMockFactory.CreateCollection();
		CommentCacheHandler = PostCommentInfrastructureMockFactory.CreateCacheHandler();
		IncludeBuilderFactory = PostCommentLikeMockFactory.CreateIncludeBuilderFactory();
	}
}
