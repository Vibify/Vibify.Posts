using Vibify.Posts.Domain.Features.PostLikes.Abstractions;
using Vibify.Posts.Tests.Features.PostLikes.Utilities;

namespace Vibify.Posts.Application.Tests.Unit.Features.PostLikes.Utilities;

public abstract class BasePostLikeApplicationCommandUnitTest : BasePostLikeCommandTest
{
	protected IApplicationMapper Mapper { get; }

	protected IPostLikeCommandService LikeService { get; }

	protected BasePostLikeApplicationCommandUnitTest()
	{
		Mapper = MockFactory.CreateMapper(PostsApplicationReference.Assembly);
		LikeService = PostLikeApplicationMockFactory.CreateCommandService();
	}
}
