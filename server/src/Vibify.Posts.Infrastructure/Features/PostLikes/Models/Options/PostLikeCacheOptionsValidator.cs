using FluentValidation;

using Vibify.Common.Domain.Features.Validations.Extensions;

namespace Vibify.Posts.Infrastructure.Features.PostLikes.Models.Options;

public class PostLikeCacheOptionsValidator : AbstractValidator<PostLikeCacheOptions>
{
	public PostLikeCacheOptionsValidator()
	{
		RuleFor(o => o.Expirations)
			.NotEmptyWithMessage();
	}
}
