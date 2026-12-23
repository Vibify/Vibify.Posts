using Vibify.Posts.Domain.Features.Users.Abstractions;

namespace Vibify.Posts.Application.Tests.Features.Users.Utilities;

public static class UserApplicationMockFactory
{
	public static IUserCommandService CreateCommandService()
	{
		return Mocker.Mock<IUserCommandService>();
	}
}
