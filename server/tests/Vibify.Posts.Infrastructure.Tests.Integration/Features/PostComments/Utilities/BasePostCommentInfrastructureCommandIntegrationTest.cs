using Vibify.Posts.Domain.Features.PostComments.Abstractions;

namespace Vibify.Posts.Infrastructure.Tests.Integration.Features.PostComments.Utilities;

public abstract class BasePostCommentInfrastructureCommandIntegrationTest : BasePostCommentWebCommandTest
{
	protected IPostCommentCommandRepository Repository { get; }

	protected IPostCommentIncludeBuilderFactory IncludeBuilderFactory { get; }

	protected BasePostCommentInfrastructureCommandIntegrationTest(PostsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		Repository = ServiceScope.GetPostCommentCommandRepository();
		IncludeBuilderFactory = ServiceScope.GetPostCommentIncludeBuilderFactory();
	}
}
