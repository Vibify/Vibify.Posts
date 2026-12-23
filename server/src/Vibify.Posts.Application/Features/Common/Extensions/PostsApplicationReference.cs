using System.Reflection;

namespace Vibify.Posts.Application.Features.Common.Extensions;

public static class PostsApplicationReference
{
	public static readonly Assembly Assembly = typeof(PostsApplicationReference).Assembly;
}
