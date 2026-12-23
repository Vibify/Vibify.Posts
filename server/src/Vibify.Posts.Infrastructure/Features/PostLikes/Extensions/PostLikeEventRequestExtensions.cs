using Vibify.Common.Infrastructure.Features.Events.Utilities;
using Vibify.Posts.Events.Features.PostLikes;

namespace Vibify.Posts.Infrastructure.Features.PostLikes.Extensions;

public static class PostLikeEventRequestExtensions
{
	extension(PostLikeEventRequest postLike)
	{
		public string GetKey()
		{
			return CommonEventKeySelectorMessages.GetKey(postLike.Id, postLike.UserId);
		}
	}
}
