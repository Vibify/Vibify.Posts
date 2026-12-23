using Vibify.Posts.Presentation.Features.PostCommentLikes.Controllers.v1;

namespace Vibify.Posts.Presentation.Tests.Integration.Features.PostCommentLikes.Utilities;

public abstract class BasePostCommentLikePresentationQueryIntegrationTest : BasePostCommentLikeWebQueryTest
{
	protected PostCommentLikeQueryController Controller { get; }

	protected UserPostCommentLikeQueryController UserController { get; }

	protected BasePostCommentLikePresentationQueryIntegrationTest(PostsWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		Controller = ServiceScope.GetPostCommentLikeQueryController();
		UserController = ServiceScope.GetUserPostCommentLikeQueryController();
	}
}
