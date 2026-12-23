using Vibify.Common.Presentation.Features.AccessTokens.Extensions;
using Vibify.Common.Presentation.Features.Controllers.Extensions;
using Vibify.Common.Presentation.Features.Databases.Extensions;
using Vibify.Common.Presentation.Features.Exceptions.Extensions;
using Vibify.Posts.Presentation.Features.PostCommentLikes.Extensions;
using Vibify.Posts.Presentation.Features.PostComments.Extensions;
using Vibify.Posts.Presentation.Features.PostLikes.Extensions;
using Vibify.Posts.Presentation.Features.Posts.Extensions;

namespace Vibify.Posts.Presentation.Features.Common.Extensions;

public static class WebApplicationExtensions
{
	extension(WebApplication application)
	{
		public WebApplication UsePresentation()
		{
			return application
				.UseForwardedHeaderPolicies()
				.UseExceptions()
				.UseCorsPolicies()
				.UseAccessTokens()
				.UseRateLimiterPolicies()
				.MapApiControllers()
				.MapHealthCheckEndpoints()
				.MapPostHub()
				.MapPostLikeHub()
				.MapPostCommentHub()
				.MapPostCommentLikeHub();
		}

		public async Task RunPresentationAsync(CancellationToken cancellationToken)
		{
			await application.UseDatabaseInitializerAsync(cancellationToken);

			await application.UseDatabaseSeederAsync(cancellationToken);

			await application.StartAsync(cancellationToken);

			await application.WaitForShutdownAsync(cancellationToken);
		}
	}
}
