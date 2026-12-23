using FluentValidation;

using Vibify.Common.Domain.Features.Validations.Extensions;

namespace Vibify.Posts.Infrastructure.Features.PostComments.Models.Options;

public class PostCommentCacheOptionsValidator : AbstractValidator<PostCommentCacheOptions>
{
	public PostCommentCacheOptionsValidator()
	{
		RuleFor(o => o.Expirations)
			.NotEmptyWithMessage();
	}
}
