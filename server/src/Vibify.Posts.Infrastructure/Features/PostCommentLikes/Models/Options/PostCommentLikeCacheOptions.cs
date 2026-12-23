using Vibify.Common.Domain.Features.Common.Abstractions;

namespace Vibify.Posts.Infrastructure.Features.PostCommentLikes.Models.Options;

public record PostCommentLikeCacheOptions(
	IDictionary<string, TimeSpan> Expirations) : IApplicationOptions
{
	public const string SectionName = "PostCommentLikeCacheConfiguration";
}
