using MassTransit;

using Vibify.Common.Infrastructure.Features.Events.Extensions;
using Vibify.Posts.Events.Features.PostCommentLikes;

namespace Vibify.Posts.Infrastructure.Features.PostCommentLikes.Extensions;

internal static class RiderRegistrationConfiguratorExtensions
{
	extension(IRiderRegistrationConfigurator riderConfigurator)
	{
		public IRiderRegistrationConfigurator MapPostCommentLikeEventProducer()
		{
			riderConfigurator
				.MapEventProducer<PostCommentLikeAddedEventRequest>(message => message.PostCommentLike.GetKey())
				.MapEventProducer<PostCommentLikeDeletedEventRequest>(message => message.PostCommentLike.GetKey());

			return riderConfigurator;
		}
	}
}
