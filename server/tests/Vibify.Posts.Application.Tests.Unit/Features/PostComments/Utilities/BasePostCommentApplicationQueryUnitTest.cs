using Vibify.Posts.Domain.Features.PostComments.Abstractions;
using Vibify.Posts.Tests.Features.PostComments.Utilities;

namespace Vibify.Posts.Application.Tests.Unit.Features.PostComments.Utilities;

public abstract class BasePostCommentApplicationQueryUnitTest : BasePostCommentQueryTest
{
	protected IApplicationMapper Mapper { get; }

	protected IPostCommentQueryService CommentService { get; }

	protected BasePostCommentApplicationQueryUnitTest()
	{
		Mapper = MockFactory.CreateMapper(PostsApplicationReference.Assembly);
		CommentService = PostCommentApplicationMockFactory.CreateQueryService();
	}
}
