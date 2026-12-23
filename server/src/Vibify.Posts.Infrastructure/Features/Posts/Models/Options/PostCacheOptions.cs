using Vibify.Common.Domain.Features.Common.Abstractions;

namespace Vibify.Posts.Infrastructure.Features.Posts.Models.Options;

public record PostCacheOptions(
	IDictionary<string, TimeSpan> Expirations) : IApplicationOptions
{
	public const string SectionName = "PostCacheConfiguration";
}
