using Vibify.Posts.Domain.Features.PostImages.Abstractions;

namespace Vibify.Posts.Infrastructure.Tests.Integration.Features.PostImages.Utilities;

public abstract class BasePostImageInfrastructureCommandIntegrationTest : BasePostImageWebCommandTest
{
	protected IPostImageCommandRepository Repository { get; }

	protected BasePostImageInfrastructureCommandIntegrationTest(PostsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		Repository = ServiceScope.GetPostImageCommandRepository();
	}
}
