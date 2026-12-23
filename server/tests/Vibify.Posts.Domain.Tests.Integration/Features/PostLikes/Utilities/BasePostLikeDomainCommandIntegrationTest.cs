using Vibify.Posts.Domain.Features.PostLikes.Abstractions;
using Vibify.Posts.Domain.Tests.Features.PostLikes.Utilities;
using Vibify.Posts.Tests.Features.PostLikes.Abstractions;
using Vibify.Posts.Tests.Features.PostLikes.Extensions;

namespace Vibify.Posts.Domain.Tests.Integration.Features.PostLikes.Utilities;

public abstract class BasePostLikeDomainCommandIntegrationTest : BasePostLikeWebCommandTest
{
	protected IPostLikeCommandService Service { get; }

	protected IPostLikeEventClient LikeEventClient { get; }

	protected IPostLikeNotificationClient LikeNotificationClient { get; }

	protected BasePostLikeDomainCommandIntegrationTest(PostsWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		Service = ServiceScope.GetPostLikeCommandService();
		LikeEventClient = webApplicationFactory.CreateLikeEventClient();
		LikeNotificationClient = webApplicationFactory.CreateLikeNotificationClient(UserId);
	}

	public override async Task InitializeAsync()
	{
		await base.InitializeAsync();
		await LikeEventClient.StartAsync(CancellationToken);
		await LikeNotificationClient.StartAsync(CancellationToken);
	}

	public override async Task DisposeAsync()
	{
		await LikeEventClient.StopAsync(CancellationToken);
		await LikeNotificationClient.StopAsync(CancellationToken);
	}
}
