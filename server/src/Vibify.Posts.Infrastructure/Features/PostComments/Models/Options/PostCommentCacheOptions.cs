using Vibify.Common.Domain.Features.Common.Abstractions;

namespace Vibify.Posts.Infrastructure.Features.PostComments.Models.Options;

public record PostCommentCacheOptions(
	IDictionary<string, TimeSpan> Expirations) : IApplicationOptions
{
	public const string SectionName = "PostCommentCacheConfiguration";
}
