using Vibify.Common.Domain.Features.Mappers.Extensions;
using Vibify.Common.Domain.Features.Validations.Extensions;
using Vibify.Posts.Domain.Features.PostCommentImages.Extensions;
using Vibify.Posts.Domain.Features.PostCommentLikes.Extensions;
using Vibify.Posts.Domain.Features.PostComments.Extensions;
using Vibify.Posts.Domain.Features.PostImages.Extensions;
using Vibify.Posts.Domain.Features.PostLikes.Extensions;
using Vibify.Posts.Domain.Features.Posts.Extensions;
using Vibify.Posts.Domain.Features.Users.Extensions;

namespace Vibify.Posts.Domain.Features.Common.Extensions;

public static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		public IServiceCollection AddDomain()
		{
			serviceCollection
				.AddUserServices()
				.AddPostServices()
				.AddPostLikeServices()
				.AddPostImageServices()
				.AddPostCommentImageServices()
				.AddPostCommentServices()
				.AddPostCommentLikeServices();

			serviceCollection
				.AddMappers(PostsDomainReference.Assembly, CommonDomainReference.Assembly)
				.AddValidations(PostsDomainReference.Assembly, CommonDomainReference.Assembly)
				.AddServicesWithMatchingInterfaces(PostsDomainReference.Assembly);

			return serviceCollection;
		}
	}
}
