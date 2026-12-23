using FluentValidation;

using Vibify.Common.Domain.Features.Validations.Extensions;
using Vibify.Common.Infrastructure.Features.Events.Models;

namespace Vibify.Posts.Infrastructure.Features.Users.Models.Options;

public class UserEventHandlerOptionsValidator : AbstractValidator<UserEventHandlerOptions>
{
	public UserEventHandlerOptionsValidator()
	{
		RuleFor(o => o.Consumers)
			.NotEmptyWithMessage();

		RuleForEach(o => o.Consumers.Values)
			.SetValidator(new KafkaConsumerOptionsValidator());
	}
}
