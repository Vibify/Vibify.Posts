using Vibify.Posts.Domain.Features.PostCommentLikes.Abstractions;
using Vibify.Posts.Tests.Features.PostCommentLikes.Utilities;

namespace Vibify.Posts.Application.Tests.Unit.Features.PostCommentLikes.Utilities;

public abstract class BasePostCommentLikeApplicationCommandUnitTest : BasePostCommentLikeCommandTest
{
	protected IApplicationMapper Mapper { get; }

	protected IPostCommentLikeCommandService CommentLikeService { get; }

	protected BasePostCommentLikeApplicationCommandUnitTest()
	{
		Mapper = MockFactory.CreateMapper(PostsApplicationReference.Assembly);
		CommentLikeService = PostCommentLikeApplicationMockFactory.CreateCommandService();
	}
}
