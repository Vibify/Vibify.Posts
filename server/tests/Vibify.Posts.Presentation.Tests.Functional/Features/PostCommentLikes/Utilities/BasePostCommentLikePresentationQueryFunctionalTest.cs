using Vibify.Common.Infrastructure.Features.AccessTokens.Abstractions;
using Vibify.Common.Tests.Features.Utilities;
using Vibify.Posts.Presentation.Tests.Features.PostCommentLikes.Abstractions;
using Vibify.Posts.Presentation.Tests.Features.PostCommentLikes.Extensions;

namespace Vibify.Posts.Presentation.Tests.Functional.Features.PostCommentLikes.Utilities;

public abstract class BasePostCommentLikePresentationQueryFunctionalTest : BasePostCommentLikeWebQueryTest
{
	protected IPostCommentLikeApiClient CommentLikeApiClient { get; }

	protected IBaseAccessTokenGenerator BaseAccessTokenGenerator { get; }

	protected BasePostCommentLikePresentationQueryFunctionalTest(PostsWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		BaseAccessTokenGenerator = ServiceScope.GetBaseAccessTokenGenerator();
		CommentLikeApiClient = webApplicationFactory.CreateCommentLikeApiClient();
	}
}
