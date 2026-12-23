using System.Reflection;

namespace Vibify.Posts.Domain.Features.Common.Extensions;

public static class PostsDomainReference
{
	public static readonly Assembly Assembly = typeof(PostsDomainReference).Assembly;
}
