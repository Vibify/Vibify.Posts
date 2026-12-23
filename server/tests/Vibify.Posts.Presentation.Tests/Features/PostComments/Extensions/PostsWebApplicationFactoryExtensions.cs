using Vibify.Common.Presentation.Tests.Features.Helpers;
using Vibify.Posts.Presentation.Tests.Features.PostComments.Abstractions;
using Vibify.Posts.Presentation.Tests.Features.PostComments.Helpers;
using Vibify.Posts.Tests.Features.Common.Utilities;

namespace Vibify.Posts.Presentation.Tests.Features.PostComments.Extensions;

public static class PostsWebApplicationFactoryExtensions
{
	extension(PostsWebApplicationFactory webApplicationFactory)
	{
		public IPostCommentApiClient CreateCommentApiClient()
		{
			return new PostCommentApiClient(new ApiClient(webApplicationFactory.CreateClient()));
		}
	}
}
