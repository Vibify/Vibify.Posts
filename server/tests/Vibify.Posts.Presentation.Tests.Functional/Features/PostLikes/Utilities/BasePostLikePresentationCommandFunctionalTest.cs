using Vibify.Common.Infrastructure.Features.AccessTokens.Abstractions;
using Vibify.Common.Tests.Features.Utilities;
using Vibify.Posts.Presentation.Tests.Features.PostLikes.Abstractions;
using Vibify.Posts.Presentation.Tests.Features.PostLikes.Extensions;
using Vibify.Posts.Tests.Features.PostLikes.Abstractions;
using Vibify.Posts.Tests.Features.PostLikes.Extensions;

namespace Vibify.Posts.Presentation.Tests.Functional.Features.PostLikes.Utilities;

public abstract class BasePostLikePresentationCommandFunctionalTest : BasePostLikeWebCommandTest
{
	protected IPostLikeApiClient LikeApiClient { get; }

	protected IPostLikeEventClient LikeEventClient { get; }

	protected IPostLikeNotificationClient LikeNotificationClient { get; }

	protected IBaseAccessTokenGenerator BaseAccessTokenGenerator { get; }

	protected BasePostLikePresentationCommandFunctionalTest(PostsWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		LikeApiClient = webApplicationFactory.CreateLikeApiClient();
		LikeEventClient = webApplicationFactory.CreateLikeEventClient();
		BaseAccessTokenGenerator = ServiceScope.GetBaseAccessTokenGenerator();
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
