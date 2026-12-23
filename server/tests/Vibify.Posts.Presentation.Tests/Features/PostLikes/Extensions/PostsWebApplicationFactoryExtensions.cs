using Vibify.Common.Presentation.Tests.Features.Helpers;
using Vibify.Posts.Presentation.Tests.Features.PostLikes.Abstractions;
using Vibify.Posts.Presentation.Tests.Features.PostLikes.Helpers;
using Vibify.Posts.Tests.Features.Common.Utilities;

namespace Vibify.Posts.Presentation.Tests.Features.PostLikes.Extensions;

public static class PostsWebApplicationFactoryExtensions
{
	extension(PostsWebApplicationFactory webApplicationFactory)
	{
		public IPostLikeApiClient CreateLikeApiClient()
		{
			return new PostLikeApiClient(new ApiClient(webApplicationFactory.CreateClient()));
		}
	}
}
