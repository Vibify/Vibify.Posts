using Vibify.Posts.Presentation.Features.PostLikes.Controllers.v1;

namespace Vibify.Posts.Presentation.Tests.Integration.Features.PostLikes.Utilities;

public abstract class BasePostLikePresentationQueryIntegrationTest : BasePostLikeWebQueryTest
{
	protected PostLikeQueryController Controller { get; }

	protected UserPostLikeQueryController UserController { get; }

	protected BasePostLikePresentationQueryIntegrationTest(PostsWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		Controller = ServiceScope.GetPostLikeQueryController();
		UserController = ServiceScope.GetUserPostLikeQueryController();
	}
}
