using Vibify.Posts.Domain.Features.PostCommentLikes.Abstractions;
using Vibify.Posts.Tests.Features.PostCommentLikes.Utilities;

namespace Vibify.Posts.Application.Tests.Unit.Features.PostCommentLikes.Utilities;

public abstract class BasePostCommentLikeApplicationQueryUnitTest : BasePostCommentLikeQueryTest
{
	protected IApplicationMapper Mapper { get; }

	protected IPostCommentLikeQueryService CommentLikeService { get; }

	protected BasePostCommentLikeApplicationQueryUnitTest()
	{
		Mapper = MockFactory.CreateMapper(PostsApplicationReference.Assembly);
		CommentLikeService = PostCommentLikeApplicationMockFactory.CreateQueryService();
	}
}
