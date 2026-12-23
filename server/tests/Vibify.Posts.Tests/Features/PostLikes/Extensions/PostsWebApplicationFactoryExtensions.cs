using Vibify.Common.Tests.Features.Extensions;
using Vibify.Common.Tests.Features.Helpers;
using Vibify.Posts.Presentation.Features.PostLikes.Utilities;
using Vibify.Posts.Tests.Features.PostLikes.Abstractions;
using Vibify.Posts.Tests.Features.PostLikes.Helpers;

namespace Vibify.Posts.Tests.Features.PostLikes.Extensions;

public static class PostsWebApplicationFactoryExtensions
{
	extension(PostsWebApplicationFactory webApplicationFactory)
	{
		public IPostLikeEventClient CreateLikeEventClient()
		{
			var eventClient = webApplicationFactory.Services.GetEventClient();

			return new PostLikeEventClient(eventClient);
		}

		public IPostLikeNotificationClient CreateLikeNotificationClient(UserId userId)
		{
			var connection = webApplicationFactory.CreateHubConnection(userId.Id, PostLikeRoutes.Hub);

			return new PostLikeNotificationClient(new NotificationClient(connection));
		}
	}
}
