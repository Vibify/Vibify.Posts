using Vibify.Posts.Domain.Features.PostCommentLikes.Abstractions;
using Vibify.Posts.Domain.Tests.Features.PostCommentLikes.Utilities;

namespace Vibify.Posts.Domain.Tests.Integration.Features.PostCommentLikes.Utilities;

public abstract class BasePostCommentLikeDomainQueryIntegrationTest : BasePostCommentLikeWebQueryTest
{
	protected IPostCommentLikeQueryService Service { get; }

	protected BasePostCommentLikeDomainQueryIntegrationTest(PostsWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		Service = ServiceScope.GetPostCommentLikeQueryService();
	}
}
