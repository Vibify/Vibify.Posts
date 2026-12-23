using Vibify.Common.Domain.Features.AccessTokens.Models;
using Vibify.Common.Presentation.Features.Authorizations.Extensions;
using Vibify.Posts.Presentation.Features.Posts.Helpers.Authorizations;
using Vibify.Posts.Presentation.Features.Posts.Models.Requests;
using Vibify.Posts.Presentation.Features.Posts.Models.Requirements;
using Vibify.Posts.Presentation.Features.Posts.Utilities;

namespace Vibify.Posts.Presentation.Features.Posts.Extensions;

internal static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		internal IServiceCollection AddPostServices()
		{
			serviceCollection.AddAuthorizationHandler<PostOwnerAuthorizationHandler>();

			serviceCollection.AddAuthorizationBuilder()
				.AddRequirementPolicy(PostAuthorizationPolicies.Update, new PostUpdateRequirement(nameof(UpdatePostApiRequest.Id)))
				.AddRequirementPolicy(PostAuthorizationPolicies.Delete, new PostDeleteRequirement(nameof(DeletePostApiRequest.Id), [Role.Admin]));

			return serviceCollection;
		}
	}
}
