using Vibify.Common.Tests.Features.Extensions;
using Vibify.Common.Tests.Features.Helpers;
using Vibify.Posts.Presentation.Features.PostComments.Utilities;
using Vibify.Posts.Tests.Features.PostComments.Abstractions;
using Vibify.Posts.Tests.Features.PostComments.Helpers;

namespace Vibify.Posts.Tests.Features.PostComments.Extensions;

public static class PostsWebApplicationFactoryExtensions
{
	extension(PostsWebApplicationFactory webApplicationFactory)
	{
		public IPostCommentEventClient CreateCommentEventClient()
		{
			var eventClient = webApplicationFactory.Services.GetEventClient();

			return new PostCommentEventClient(eventClient);
		}

		public IPostCommentNotificationClient CreateCommentNotificationClient(UserId userId)
		{
			var connection = webApplicationFactory.CreateHubConnection(userId.Id, PostCommentRoutes.Hub);

			return new PostCommentNotificationClient(new NotificationClient(connection));
		}
	}
}
