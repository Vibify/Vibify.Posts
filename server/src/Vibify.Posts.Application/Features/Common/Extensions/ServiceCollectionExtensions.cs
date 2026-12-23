using Vibify.Common.Application.Features.Common.Extensions;
using Vibify.Common.Application.Features.Requests.Extensions;
using Vibify.Common.Domain.Features.Mappers.Extensions;
using Vibify.Posts.Application.Features.PostCommentLikes.Extensions;

namespace Vibify.Posts.Application.Features.Common.Extensions;

public static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		public IServiceCollection AddApplication()
		{
			serviceCollection
				.AddUserServices()
				.AddPostServices()
				.AddPostLikeServices()
				.AddPostCommentServices()
				.AddPostCommentLikeServices();

			serviceCollection
				.AddRequests(PostsApplicationReference.Assembly)
				.AddMappers(PostsApplicationReference.Assembly, CommonApplicationReference.Assembly)
				.AddValidations(PostsApplicationReference.Assembly);

			return serviceCollection;
		}
	}
}
