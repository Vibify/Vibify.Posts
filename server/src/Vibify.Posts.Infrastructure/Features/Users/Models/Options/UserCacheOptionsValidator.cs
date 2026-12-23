using FluentValidation;

using Vibify.Common.Domain.Features.Validations.Extensions;

namespace Vibify.Posts.Infrastructure.Features.Users.Models.Options;

public class UserCacheOptionsValidator : AbstractValidator<UserCacheOptions>
{
	public UserCacheOptionsValidator()
	{
		RuleFor(o => o.Expirations)
			.NotEmptyWithMessage();
	}
}
