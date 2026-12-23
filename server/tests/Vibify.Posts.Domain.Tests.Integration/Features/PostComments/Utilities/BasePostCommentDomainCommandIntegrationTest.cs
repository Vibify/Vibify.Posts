using Vibify.Posts.Domain.Features.PostComments.Abstractions;
using Vibify.Posts.Domain.Tests.Features.PostComments.Utilities;
using Vibify.Posts.Tests.Features.PostComments.Abstractions;
using Vibify.Posts.Tests.Features.PostComments.Extensions;

namespace Vibify.Posts.Domain.Tests.Integration.Features.PostComments.Utilities;

public abstract class BasePostCommentDomainCommandIntegrationTest : BasePostCommentWebCommandTest
{
	protected IPostCommentCommandService Service { get; }

	protected IPostCommentEventClient CommentEventClient { get; }

	protected IPostCommentNotificationClient CommentNotificationClient { get; }

	protected BasePostCommentDomainCommandIntegrationTest(PostsWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		Service = ServiceScope.GetPostCommentCommandService();
		CommentEventClient = webApplicationFactory.CreateCommentEventClient();
		CommentNotificationClient = webApplicationFactory.CreateCommentNotificationClient(UserId);
	}

	public override async Task InitializeAsync()
	{
		await base.InitializeAsync();
		await CommentEventClient.StartAsync(CancellationToken);
		await CommentNotificationClient.StartAsync(CancellationToken);
	}

	public override async Task DisposeAsync()
	{
		await CommentEventClient.StopAsync(CancellationToken);
		await CommentNotificationClient.StopAsync(CancellationToken);
	}
}
