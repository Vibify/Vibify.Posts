using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

using Vibify.Common.Domain.Features.Mappers.Extensions;
using Vibify.Common.Domain.Features.Validations.Extensions;
using Vibify.Common.Infrastructure.Features.AccessTokens.Extensions;
using Vibify.Common.Infrastructure.Features.Caches.Extensions;
using Vibify.Common.Infrastructure.Features.Common.Extensions;
using Vibify.Common.Infrastructure.Features.DateTimes.Extensions;
using Vibify.Common.Infrastructure.Features.Events.Extensions;
using Vibify.Common.Infrastructure.Features.Guids.Extensions;
using Vibify.Common.Infrastructure.Features.Hubs.Extensions;
using Vibify.Common.Infrastructure.Features.Images.Extensions;
using Vibify.Common.Infrastructure.Features.Jsons.Extensions;
using Vibify.Common.Infrastructure.Features.OutboxEvents.Extensions;
using Vibify.Common.Infrastructure.Features.Summarizers.Extensions;
using Vibify.Common.Infrastructure.Features.Telemetries.Extensions;
using Vibify.Posts.Infrastructure.Features.Common.Utilities;
using Vibify.Posts.Infrastructure.Features.PostCommentImages.Extensions;
using Vibify.Posts.Infrastructure.Features.PostCommentLikes.Extensions;
using Vibify.Posts.Infrastructure.Features.PostImages.Extensions;
using Vibify.Posts.Infrastructure.Features.PostLikes.Extensions;

namespace Vibify.Posts.Infrastructure.Features.Common.Extensions;

public static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		public IServiceCollection AddInfrastructure(
			IConfiguration configuration,
			IWebHostEnvironment webHostEnvironment)
		{
			serviceCollection.AddServicesWithMatchingInterfaces(PostsInfrastructureReference.Assembly);

			serviceCollection
				.AddUserServices()
				.AddPostServices()
				.AddPostLikeServices()
				.AddPostImageServices()
				.AddPostCommentImageServices()
				.AddPostCommentServices()
				.AddPostCommentLikeServices();

			serviceCollection
				.AddTelemetries(configuration, webHostEnvironment)
				.AddMappers(PostsInfrastructureReference.Assembly, CommonInfrastructureReference.Assembly)
				.AddValidations(PostsInfrastructureReference.Assembly, CommonInfrastructureReference.Assembly)
				.AddDatabases(configuration, PostsInfrastructureReference.Assembly, CommonInfrastructureReference.Assembly)
				.AddEvents(configuration, riderConfigurator => riderConfigurator.MapPostEventProducer().MapPostCommentEventProducer().MapPostLikeEventProducer().MapPostCommentLikeEventProducer(), (context, kafkaConfigurator) => kafkaConfigurator.MapUserEventHandler(context, PostsEventHandlerUtilities.Prefix), PostsInfrastructureReference.Assembly)
				.AddOutboxEvents()
				.AddAccessTokens(configuration)
				.AddCaches(configuration)
				.AddHubs(configuration)
				.AddImages(configuration)
				.AddSummarizers(configuration)
				.AddJsons()
				.AddGuids()
				.AddDateTimes();

			return serviceCollection;
		}
	}
}
