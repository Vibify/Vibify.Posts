using Vibify.Common.Infrastructure.Features.Events.Utilities;
using Vibify.Posts.Events.Features.Posts;

namespace Vibify.Posts.Infrastructure.Features.Posts.Extensions;

public static class PostEventRequestExtensions
{
	extension(PostEventRequest post)
	{
		public string GetKey()
		{
			return CommonEventKeySelectorMessages.GetKey(post.Id);
		}
	}
}
