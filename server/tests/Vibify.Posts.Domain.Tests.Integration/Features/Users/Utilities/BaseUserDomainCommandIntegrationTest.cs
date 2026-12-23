using Vibify.Posts.Domain.Features.Users.Abstractions;
using Vibify.Posts.Domain.Tests.Features.Users.Utilities;

namespace Vibify.Posts.Domain.Tests.Integration.Features.Users.Utilities;

public abstract class BaseUserDomainCommandIntegrationTest : BaseUserWebCommandTest
{
	protected IUserCommandService UserService { get; }

	protected BaseUserDomainCommandIntegrationTest(PostsWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		UserService = ServiceScope.GetUserCommandService();
	}
}
