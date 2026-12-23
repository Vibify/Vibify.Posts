using Vibify.Common.Domain.Features.AccessTokens.Models;
using Vibify.Common.Presentation.Features.Authorizations.Extensions;
using Vibify.Posts.Presentation.Features.PostComments.Helpers.Authorizations;
using Vibify.Posts.Presentation.Features.PostComments.Models.Requests;
using Vibify.Posts.Presentation.Features.PostComments.Models.Requirements;
using Vibify.Posts.Presentation.Features.PostComments.Utilities;

namespace Vibify.Posts.Presentation.Features.PostComments.Extensions;

internal static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		internal IServiceCollection AddPostCommentServices()
		{
			serviceCollection.AddAuthorizationHandler<PostCommentOwnerAuthorizationHandler>();

			serviceCollection.AddAuthorizationBuilder()
				.AddRequirementPolicy(PostCommentAuthorizationPolicies.Update, new PostCommentUpdateRequirement(nameof(UpdatePostCommentApiRequest.Id), nameof(UpdatePostCommentApiRequest.CommentId)))
				.AddRequirementPolicy(PostCommentAuthorizationPolicies.Delete, new PostCommentDeleteRequirement(nameof(DeletePostCommentApiRequest.Id), nameof(DeletePostCommentApiRequest.CommentId), [Role.Admin]));

			return serviceCollection;
		}
	}
}
