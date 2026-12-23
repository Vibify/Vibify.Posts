using Vibify.Posts.Infrastructure.Tests.Features.Users.Abstractions;
using Vibify.Posts.Infrastructure.Tests.Features.Users.Helpers;
using Vibify.Posts.Tests.Features.Common.Utilities;

namespace Vibify.Posts.Infrastructure.Tests.Features.Users.Extensions;

public static class PostsWebApplicationFactoryExtensions
{
	extension(PostsWebApplicationFactory webApplicationFactory)
	{
		public IUserEventClient CreateUserEventClient()
		{
			var eventClient = webApplicationFactory.Services.GetEventClient();

			return new UserEventClient(eventClient);
		}
	}
}
