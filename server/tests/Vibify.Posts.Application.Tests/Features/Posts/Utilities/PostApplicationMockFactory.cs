using Vibify.Posts.Domain.Features.Posts.Abstractions;

namespace Vibify.Posts.Application.Tests.Features.Posts.Utilities;

public static class PostApplicationMockFactory
{
	public static IPostCommandService CreateCommandService()
	{
		return Mocker.Mock<IPostCommandService>();
	}

	public static IPostQueryService CreateQueryService()
	{
		return Mocker.Mock<IPostQueryService>();
	}
}
