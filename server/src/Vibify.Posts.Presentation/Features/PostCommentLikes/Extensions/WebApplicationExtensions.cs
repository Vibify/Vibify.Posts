using Vibify.Posts.Presentation.Features.PostCommentLikes.Helpers;
using Vibify.Posts.Presentation.Features.PostCommentLikes.Utilities;

namespace Vibify.Posts.Presentation.Features.PostCommentLikes.Extensions;

public static class WebApplicationExtensions
{
	extension(WebApplication application)
	{
		public WebApplication MapPostCommentLikeHub()
		{
			application.MapHub<PostCommentLikeHub>(PostCommentLikeRoutes.Hub);

			return application;
		}
	}
}
