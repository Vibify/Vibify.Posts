using Vibify.Posts.Domain.Features.PostLikes.Abstractions;
using Vibify.Posts.Tests.Features.PostLikes.Utilities;

namespace Vibify.Posts.Application.Tests.Unit.Features.PostLikes.Utilities;

public abstract class BasePostLikeApplicationQueryUnitTest : BasePostLikeQueryTest
{
	protected IApplicationMapper Mapper { get; }

	protected IPostLikeQueryService LikeService { get; }

	protected BasePostLikeApplicationQueryUnitTest()
	{
		Mapper = MockFactory.CreateMapper(PostsApplicationReference.Assembly);
		LikeService = PostLikeApplicationMockFactory.CreateQueryService();
	}
}
