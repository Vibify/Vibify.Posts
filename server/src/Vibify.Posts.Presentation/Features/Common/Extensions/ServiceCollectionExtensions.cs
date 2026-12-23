using Vibify.Common.Domain.Features.Mappers.Extensions;
using Vibify.Common.Domain.Features.Validations.Extensions;
using Vibify.Common.Presentation.Features.Common.Extensions;
using Vibify.Common.Presentation.Features.Common.Models;
using Vibify.Common.Presentation.Features.Controllers.Extensions;
using Vibify.Common.Presentation.Features.Exceptions.Extensions;
using Vibify.Posts.Presentation.Features.PostCommentLikes.Extensions;
using Vibify.Posts.Presentation.Features.PostComments.Extensions;
using Vibify.Posts.Presentation.Features.PostLikes.Extensions;
using Vibify.Posts.Presentation.Features.Posts.Extensions;
using Vibify.Posts.Presentation.Features.Users.Extensions;

namespace Vibify.Posts.Presentation.Features.Common.Extensions;

public static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		public IServiceCollection AddPresentation(IConfiguration configuration)
		{
			serviceCollection
				.AddUserServices()
				.AddPostServices()
				.AddPostLikeServices()
				.AddPostCommentServices()
				.AddPostCommentLikeServices();

			serviceCollection
				.AddValidatedOptions<MainOptions>(MainOptions.SectionName)
				.AddServicesWithMatchingInterfaces(PostsPresentationReference.Assembly)
				.AddApiControllers()
				.AddMappers(PostsPresentationReference.Assembly, CommonPresentationReference.Assembly)
				.AddValidations(PostsPresentationReference.Assembly, CommonPresentationReference.Assembly)
				.AddAuthorizationPolicies()
				.AddCorsPolicies(configuration)
				.AddRateLimiterPolicies(configuration)
				.AddExceptions();

			return serviceCollection;
		}
	}
}
