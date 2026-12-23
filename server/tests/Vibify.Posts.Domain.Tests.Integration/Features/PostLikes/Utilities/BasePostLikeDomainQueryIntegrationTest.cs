using Vibify.Posts.Domain.Features.PostLikes.Abstractions;
using Vibify.Posts.Domain.Tests.Features.PostLikes.Utilities;

namespace Vibify.Posts.Domain.Tests.Integration.Features.PostLikes.Utilities;

public abstract class BasePostLikeDomainQueryIntegrationTest : BasePostLikeWebQueryTest
{
	protected IPostLikeQueryService Service { get; }

	protected BasePostLikeDomainQueryIntegrationTest(PostsWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		Service = ServiceScope.GetPostLikeQueryService();
	}
}
