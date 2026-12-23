using FluentValidation;

using Vibify.Common.Domain.Features.Validations.Extensions;

namespace Vibify.Posts.Infrastructure.Features.PostCommentLikes.Models.Options;

public class PostCommentLikeCacheOptionsValidator : AbstractValidator<PostCommentLikeCacheOptions>
{
	public PostCommentLikeCacheOptionsValidator()
	{
		RuleFor(o => o.Expirations)
			.NotEmptyWithMessage();
	}
}
