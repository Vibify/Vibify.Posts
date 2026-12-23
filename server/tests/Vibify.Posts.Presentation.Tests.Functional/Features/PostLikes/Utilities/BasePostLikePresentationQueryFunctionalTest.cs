using Vibify.Common.Infrastructure.Features.AccessTokens.Abstractions;
using Vibify.Common.Tests.Features.Utilities;
using Vibify.Posts.Presentation.Tests.Features.PostLikes.Abstractions;
using Vibify.Posts.Presentation.Tests.Features.PostLikes.Extensions;

namespace Vibify.Posts.Presentation.Tests.Functional.Features.PostLikes.Utilities;

public abstract class BasePostLikePresentationQueryFunctionalTest : BasePostLikeWebQueryTest
{
	protected IPostLikeApiClient LikeApiClient { get; }

	protected IBaseAccessTokenGenerator BaseAccessTokenGenerator { get; }

	protected BasePostLikePresentationQueryFunctionalTest(PostsWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		LikeApiClient = webApplicationFactory.CreateLikeApiClient();
		BaseAccessTokenGenerator = ServiceScope.GetBaseAccessTokenGenerator();
	}
}
