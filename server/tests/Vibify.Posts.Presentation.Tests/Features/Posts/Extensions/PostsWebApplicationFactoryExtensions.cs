using Vibify.Common.Presentation.Tests.Features.Helpers;
using Vibify.Posts.Presentation.Tests.Features.Posts.Abstractions;
using Vibify.Posts.Presentation.Tests.Features.Posts.Helpers;
using Vibify.Posts.Tests.Features.Common.Utilities;

namespace Vibify.Posts.Presentation.Tests.Features.Posts.Extensions;

public static class PostsWebApplicationFactoryExtensions
{
	extension(PostsWebApplicationFactory webApplicationFactory)
	{
		public IPostApiClient CreateApiClient()
		{
			return new PostApiClient(new ApiClient(webApplicationFactory.CreateClient()));
		}
	}
}
