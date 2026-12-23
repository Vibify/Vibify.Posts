using Vibify.Posts.Presentation.Features.PostCommentLikes.Controllers.v1;
using Vibify.Posts.Tests.Features.PostCommentLikes.Abstractions;
using Vibify.Posts.Tests.Features.PostCommentLikes.Extensions;

namespace Vibify.Posts.Presentation.Tests.Integration.Features.PostCommentLikes.Utilities;

public abstract class BasePostCommentLikePresentationCommandIntegrationTest : BasePostCommentLikeWebCommandTest
{
	protected PostCommentLikeCommandController Controller { get; }

	protected IPostCommentLikeEventClient CommentLikeEventClient { get; }

	protected IPostCommentLikeNotificationClient CommentLikeNotificationClient { get; }

	protected BasePostCommentLikePresentationCommandIntegrationTest(PostsWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		Controller = ServiceScope.GetPostCommentLikeCommandController();
		CommentLikeEventClient = webApplicationFactory.CreateCommentLikeEventClient();
		CommentLikeNotificationClient = webApplicationFactory.CreateCommentLikeNotificationClient(UserId);
	}

	public override async Task InitializeAsync()
	{
		await base.InitializeAsync();
		await CommentLikeEventClient.StartAsync(CancellationToken);
		await CommentLikeNotificationClient.StartAsync(CancellationToken);
	}

	public override async Task DisposeAsync()
	{
		await CommentLikeEventClient.StopAsync(CancellationToken);
		await CommentLikeNotificationClient.StopAsync(CancellationToken);
	}
}
