using Vibify.Posts.Domain.Features.PostCommentLikes.Abstractions;

namespace Vibify.Posts.Infrastructure.Tests.Integration.Features.PostCommentLikes.Utilities;

public abstract class BasePostCommentLikeInfrastructureQueryIntegrationTest : BasePostCommentLikeWebQueryTest
{
	protected IPostCommentLikeQueryRepository Repository { get; }

	protected BasePostCommentLikeInfrastructureQueryIntegrationTest(PostsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		Repository = ServiceScope.GetPostCommentLikeQueryRepository();
	}
}
