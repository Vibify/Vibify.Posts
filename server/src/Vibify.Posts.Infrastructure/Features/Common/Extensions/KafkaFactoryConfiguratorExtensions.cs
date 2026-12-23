using MassTransit;

using Microsoft.Extensions.Configuration;

using Vibify.Common.Infrastructure.Features.Events.Extensions;
using Vibify.Common.Infrastructure.Features.Events.Utilities;
using Vibify.Identity.Events.Features.Users;
using Vibify.Posts.Infrastructure.Features.Users.EventHandlers;
using Vibify.Posts.Infrastructure.Features.Users.Models.Options;

namespace Vibify.Posts.Infrastructure.Features.Common.Extensions;

public static class KafkaFactoryConfiguratorExtensions
{
	extension(IKafkaFactoryConfigurator kafkaConfigurator)
	{
		public IKafkaFactoryConfigurator MapUserEventHandler(IRiderRegistrationContext context, string prefix)
		{
			var consumerOptions = context
				.GetRequiredService<IConfiguration>()
				.GetOptions<UserEventHandlerOptions>(UserEventHandlerOptions.SectionName)
				.Consumers;

			kafkaConfigurator
				.MapEventHandler<UserAddedEventRequest, UserAddedEventHandler>(context, prefix, consumerOptions[EventUtilities.GetName<UserAddedEventRequest>()])
				.MapEventHandler<UserUpdatedEventRequest, UserUpdatedEventHandler>(context, prefix, consumerOptions[EventUtilities.GetName<UserUpdatedEventRequest>()])
				.MapEventHandler<UserDeletedEventRequest, UserDeletedEventHandler>(context, prefix, consumerOptions[EventUtilities.GetName<UserDeletedEventRequest>()]);

			return kafkaConfigurator;
		}
	}
}
