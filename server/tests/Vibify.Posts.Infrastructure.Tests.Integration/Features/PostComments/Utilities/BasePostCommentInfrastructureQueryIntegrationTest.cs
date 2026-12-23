using Vibify.Posts.Domain.Features.PostComments.Abstractions;

namespace Vibify.Posts.Infrastructure.Tests.Integration.Features.PostComments.Utilities;

public abstract class BasePostCommentInfrastructureQueryIntegrationTest : BasePostCommentWebQueryTest
{
	protected IPostCommentQueryRepository Repository { get; }

	protected BasePostCommentInfrastructureQueryIntegrationTest(PostsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		Repository = ServiceScope.GetPostCommentQueryRepository();
	}
}
