using Vibify.Posts.Presentation.Features.PostLikes.Helpers;
using Vibify.Posts.Presentation.Features.PostLikes.Utilities;

namespace Vibify.Posts.Presentation.Features.PostLikes.Extensions;

public static class WebApplicationExtensions
{
	extension(WebApplication application)
	{
		public WebApplication MapPostLikeHub()
		{
			application.MapHub<PostLikeHub>(PostLikeRoutes.Hub);

			return application;
		}
	}
}
