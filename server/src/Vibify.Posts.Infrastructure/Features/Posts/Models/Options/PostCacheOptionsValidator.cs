using FluentValidation;

using Vibify.Common.Domain.Features.Validations.Extensions;

namespace Vibify.Posts.Infrastructure.Features.Posts.Models.Options;

public class PostCacheOptionsValidator : AbstractValidator<PostCacheOptions>
{
	public PostCacheOptionsValidator()
	{
		RuleFor(o => o.Expirations)
			.NotEmptyWithMessage();
	}
}
