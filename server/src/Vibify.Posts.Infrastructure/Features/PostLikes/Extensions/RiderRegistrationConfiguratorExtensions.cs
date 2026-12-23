using MassTransit;

using Vibify.Common.Infrastructure.Features.Events.Extensions;
using Vibify.Posts.Events.Features.PostLikes;

namespace Vibify.Posts.Infrastructure.Features.PostLikes.Extensions;

internal static class RiderRegistrationConfiguratorExtensions
{
	extension(IRiderRegistrationConfigurator riderConfigurator)
	{
		public IRiderRegistrationConfigurator MapPostLikeEventProducer()
		{
			riderConfigurator
				.MapEventProducer<PostLikeAddedEventRequest>(message => message.PostLike.GetKey())
				.MapEventProducer<PostLikeDeletedEventRequest>(message => message.PostLike.GetKey());

			return riderConfigurator;
		}
	}
}
