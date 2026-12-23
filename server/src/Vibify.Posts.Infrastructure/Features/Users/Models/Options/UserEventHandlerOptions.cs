using Vibify.Common.Domain.Features.Common.Abstractions;
using Vibify.Common.Infrastructure.Features.Events.Models;

namespace Vibify.Posts.Infrastructure.Features.Users.Models.Options;

public record UserEventHandlerOptions(
	IDictionary<string, KafkaConsumerOptions> Consumers) : IApplicationOptions
{
	public const string SectionName = "UserEventHandlerConfiguration";
}
