using Vibify.Posts.Domain.Features.Posts.Abstractions;
using Vibify.Posts.Tests.Features.Posts.Utilities;

namespace Vibify.Posts.Application.Tests.Unit.Features.Posts.Utilities;

public abstract class BasePostApplicationQueryUnitTest : BasePostQueryTest
{
	protected IApplicationMapper Mapper { get; }

	protected IPostQueryService Service { get; }

	protected BasePostApplicationQueryUnitTest()
	{
		Mapper = MockFactory.CreateMapper(PostsApplicationReference.Assembly);
		Service = PostApplicationMockFactory.CreateQueryService();
	}
}
