using Vibify.Common.Tests.Features.Extensions;
using Vibify.Common.Tests.Features.Helpers;
using Vibify.Posts.Presentation.Features.PostCommentLikes.Utilities;
using Vibify.Posts.Tests.Features.PostCommentLikes.Abstractions;
using Vibify.Posts.Tests.Features.PostCommentLikes.Helpers;

namespace Vibify.Posts.Tests.Features.PostCommentLikes.Extensions;

public static class PostsWebApplicationFactoryExtensions
{
	extension(PostsWebApplicationFactory webApplicationFactory)
	{
		public IPostCommentLikeEventClient CreateCommentLikeEventClient()
		{
			var eventClient = webApplicationFactory.Services.GetEventClient();

			return new PostCommentLikeEventClient(eventClient);
		}

		public IPostCommentLikeNotificationClient CreateCommentLikeNotificationClient(UserId userId)
		{
			var connection = webApplicationFactory.CreateHubConnection(userId.Id, PostCommentLikeRoutes.Hub);

			return new PostCommentLikeNotificationClient(new NotificationClient(connection));
		}
	}
}
