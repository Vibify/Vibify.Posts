using Vibify.Common.Tests.Features.Extensions;
using Vibify.Common.Tests.Features.Helpers;
using Vibify.Posts.Presentation.Features.Posts.Utilities;
using Vibify.Posts.Tests.Features.Posts.Abstractions;
using Vibify.Posts.Tests.Features.Posts.Helpers;

namespace Vibify.Posts.Tests.Features.Posts.Extensions;

public static class PostsWebApplicationFactoryExtensions
{
	extension(PostsWebApplicationFactory webApplicationFactory)
	{
		public IPostEventClient CreateEventClient()
		{
			var eventClient = webApplicationFactory.Services.GetEventClient();

			return new PostEventClient(eventClient);
		}

		public IPostNotificationClient CreateNotificationClient(UserId userId)
		{
			var connection = webApplicationFactory.CreateHubConnection(userId.Id, PostRoutes.Hub);

			return new PostNotificationClient(new NotificationClient(connection));
		}
	}
}
