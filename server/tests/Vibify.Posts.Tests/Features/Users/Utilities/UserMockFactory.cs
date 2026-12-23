using Vibify.Posts.Domain.Features.Users.Abstractions;
using Vibify.Posts.Domain.Features.Users.Helpers;

namespace Vibify.Posts.Tests.Features.Users.Utilities;

public static class UserMockFactory
{
	public static IUserIncludeBuilderFactory CreateIncludeBuilderFactory()
	{
		return new UserIncludeBuilderFactory(new UserIncludeDescriptorFactory());
	}
}
