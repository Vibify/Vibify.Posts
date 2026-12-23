using Vibify.Posts.Domain.Features.Posts.Abstractions;
using Vibify.Posts.Domain.Tests.Features.Posts.Utilities;

namespace Vibify.Posts.Domain.Tests.Integration.Features.Posts.Utilities;

public abstract class BasePostDomainQueryIntegrationTest : BasePostWebQueryTest
{
	protected IPostQueryService Service { get; }

	protected BasePostDomainQueryIntegrationTest(PostsWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		Service = ServiceScope.GetPostQueryService();
	}
}
