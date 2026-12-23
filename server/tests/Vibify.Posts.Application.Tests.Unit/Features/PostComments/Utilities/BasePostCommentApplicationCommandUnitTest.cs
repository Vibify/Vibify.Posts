using Vibify.Posts.Domain.Features.PostComments.Abstractions;
using Vibify.Posts.Tests.Features.PostComments.Utilities;

namespace Vibify.Posts.Application.Tests.Unit.Features.PostComments.Utilities;

public abstract class BasePostCommentApplicationCommandUnitTest : BasePostCommentCommandTest
{
	protected IApplicationMapper Mapper { get; }

	protected IPostCommentCommandService CommentService { get; }

	protected BasePostCommentApplicationCommandUnitTest()
	{
		Mapper = MockFactory.CreateMapper(PostsApplicationReference.Assembly);
		CommentService = PostCommentApplicationMockFactory.CreateCommandService();
	}
}
