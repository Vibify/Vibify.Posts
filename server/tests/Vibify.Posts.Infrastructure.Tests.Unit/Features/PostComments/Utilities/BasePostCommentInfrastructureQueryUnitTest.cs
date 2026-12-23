using Vibify.Posts.Domain.Features.PostComments.Abstractions;
using Vibify.Posts.Infrastructure.Features.PostComments.Abstractions;
using Vibify.Posts.Tests.Features.PostComments.Utilities;

namespace Vibify.Posts.Infrastructure.Tests.Unit.Features.PostComments.Utilities;

public abstract class BasePostCommentInfrastructureQueryUnitTest : BasePostCommentQueryTest
{
	protected IPostCommentFluent Fluent { get; }

	protected IPostCommentCollection Collection { get; }

	protected IPostCommentResponseFluent ResponseFluent { get; }

	protected IPostCommentCacheHandler CommentCacheHandler { get; }

	protected IPostIncludeBuilderFactory IncludeBuilderFactory { get; }

	protected IPostCommentIncludeBuilderFactory CommentIncludeBuilderFactory { get; }

	protected BasePostCommentInfrastructureQueryUnitTest()
	{
		Fluent = PostCommentInfrastructureMockFactory.CreateFluent();
		Collection = PostCommentInfrastructureMockFactory.CreateCollection();
		ResponseFluent = PostCommentInfrastructureMockFactory.CreateResponseFluent();
		CommentCacheHandler = PostCommentInfrastructureMockFactory.CreateCacheHandler();
		IncludeBuilderFactory = PostMockFactory.CreateIncludeBuilderFactory();
		CommentIncludeBuilderFactory = PostCommentMockFactory.CreateIncludeBuilderFactory();
	}
}
