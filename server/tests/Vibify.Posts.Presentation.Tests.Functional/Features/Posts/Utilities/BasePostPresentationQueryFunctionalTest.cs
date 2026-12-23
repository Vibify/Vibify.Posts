using Vibify.Common.Infrastructure.Features.AccessTokens.Abstractions;
using Vibify.Common.Tests.Features.Utilities;
using Vibify.Posts.Presentation.Tests.Features.Posts.Abstractions;
using Vibify.Posts.Presentation.Tests.Features.Posts.Extensions;

namespace Vibify.Posts.Presentation.Tests.Functional.Features.Posts.Utilities;

public abstract class BasePostPresentationQueryFunctionalTest : BasePostWebQueryTest
{
	protected IPostApiClient ApiClient { get; }

	protected IBaseAccessTokenGenerator BaseAccessTokenGenerator { get; }

	protected BasePostPresentationQueryFunctionalTest(PostsWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		ApiClient = webApplicationFactory.CreateApiClient();
		BaseAccessTokenGenerator = ServiceScope.GetBaseAccessTokenGenerator();
	}
}
