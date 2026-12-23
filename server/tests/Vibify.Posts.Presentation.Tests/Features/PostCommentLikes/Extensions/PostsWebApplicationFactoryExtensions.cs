using Vibify.Common.Presentation.Tests.Features.Helpers;
using Vibify.Posts.Presentation.Tests.Features.PostCommentLikes.Abstractions;
using Vibify.Posts.Presentation.Tests.Features.PostCommentLikes.Helpers;
using Vibify.Posts.Tests.Features.Common.Utilities;

namespace Vibify.Posts.Presentation.Tests.Features.PostCommentLikes.Extensions;

public static class PostsWebApplicationFactoryExtensions
{
	extension(PostsWebApplicationFactory webApplicationFactory)
	{
		public IPostCommentLikeApiClient CreateCommentLikeApiClient()
		{
			return new PostCommentLikeApiClient(new ApiClient(webApplicationFactory.CreateClient()));
		}
	}
}
