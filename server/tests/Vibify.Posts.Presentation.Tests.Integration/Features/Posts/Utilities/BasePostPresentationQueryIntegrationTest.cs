using Vibify.Posts.Presentation.Features.Posts.Controllers.v1;

namespace Vibify.Posts.Presentation.Tests.Integration.Features.Posts.Utilities;

public abstract class BasePostPresentationQueryIntegrationTest : BasePostWebQueryTest
{
	protected PostQueryController Controller { get; }

	protected UserPostQueryController UserController { get; }

	protected BasePostPresentationQueryIntegrationTest(PostsWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		Controller = ServiceScope.GetPostQueryController();
		UserController = ServiceScope.GetUserPostQueryController();
	}
}
