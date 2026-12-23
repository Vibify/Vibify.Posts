using Vibify.Common.Infrastructure.Features.AccessTokens.Abstractions;
using Vibify.Common.Tests.Features.Utilities;
using Vibify.Posts.Presentation.Tests.Features.PostCommentLikes.Abstractions;
using Vibify.Posts.Presentation.Tests.Features.PostCommentLikes.Extensions;
using Vibify.Posts.Tests.Features.PostCommentLikes.Abstractions;
using Vibify.Posts.Tests.Features.PostCommentLikes.Extensions;

namespace Vibify.Posts.Presentation.Tests.Functional.Features.PostCommentLikes.Utilities;

public abstract class BasePostCommentLikePresentationCommandFunctionalTest : BasePostCommentLikeWebCommandTest
{
	protected IPostCommentLikeApiClient CommentLikeApiClient { get; }

	protected IPostCommentLikeEventClient CommentLikeEventClient { get; }

	protected IBaseAccessTokenGenerator BaseAccessTokenGenerator { get; }

	protected IPostCommentLikeNotificationClient CommentLikeNotificationClient { get; }

	protected BasePostCommentLikePresentationCommandFunctionalTest(PostsWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		BaseAccessTokenGenerator = ServiceScope.GetBaseAccessTokenGenerator();
		CommentLikeApiClient = webApplicationFactory.CreateCommentLikeApiClient();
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
