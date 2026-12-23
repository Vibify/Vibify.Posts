using Vibify.Posts.Domain.Features.Posts.Abstractions;
using Vibify.Posts.Tests.Features.Posts.Utilities;

namespace Vibify.Posts.Application.Tests.Unit.Features.Posts.Utilities;

public abstract class BasePostApplicationCommandUnitTest : BasePostCommandTest
{
	protected IApplicationMapper Mapper { get; }

	protected IPostCommandService Service { get; }

	protected BasePostApplicationCommandUnitTest()
	{
		Mapper = MockFactory.CreateMapper(PostsApplicationReference.Assembly);
		Service = PostApplicationMockFactory.CreateCommandService();
	}
}
