using Vibify.Posts.Presentation.Features.PostComments.Helpers;
using Vibify.Posts.Presentation.Features.PostComments.Utilities;

namespace Vibify.Posts.Presentation.Features.PostComments.Extensions;

public static class WebApplicationExtensions
{
	extension(WebApplication application)
	{
		public WebApplication MapPostCommentHub()
		{
			application.MapHub<PostCommentHub>(PostCommentRoutes.Hub);

			return application;
		}
	}
}
