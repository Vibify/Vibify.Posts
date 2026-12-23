using Vibify.Posts.Domain.Features.PostComments.Abstractions;
using Vibify.Posts.Domain.Tests.Features.PostComments.Utilities;

namespace Vibify.Posts.Domain.Tests.Integration.Features.PostComments.Utilities;

public abstract class BasePostCommentDomainQueryIntegrationTest : BasePostCommentWebQueryTest
{
	protected IPostCommentQueryService Service { get; }

	protected BasePostCommentDomainQueryIntegrationTest(PostsWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		Service = ServiceScope.GetPostCommentQueryService();
	}
}
