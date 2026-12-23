using Vibify.Posts.Presentation.Features.Posts.Controllers.v1;
using Vibify.Posts.Tests.Features.Posts.Abstractions;
using Vibify.Posts.Tests.Features.Posts.Extensions;

namespace Vibify.Posts.Presentation.Tests.Integration.Features.Posts.Utilities;

public abstract class BasePostPresentationCommandIntegrationTest : BasePostWebCommandTest
{
	protected PostCommandController Controller { get; }

	protected IPostEventClient EventClient { get; }

	protected IPostNotificationClient NotificationClient { get; }

	protected BasePostPresentationCommandIntegrationTest(PostsWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		Controller = ServiceScope.GetPostCommandController();
		EventClient = webApplicationFactory.CreateEventClient();
		NotificationClient = webApplicationFactory.CreateNotificationClient(UserId);
	}

	public override async Task InitializeAsync()
	{
		await base.InitializeAsync();
		await EventClient.StartAsync(CancellationToken);
		await NotificationClient.StartAsync(CancellationToken);
	}

	public override async Task DisposeAsync()
	{
		await EventClient.StopAsync(CancellationToken);
		await NotificationClient.StopAsync(CancellationToken);
	}
}
