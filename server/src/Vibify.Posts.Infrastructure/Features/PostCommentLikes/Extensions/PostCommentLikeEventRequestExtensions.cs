using Vibify.Common.Infrastructure.Features.Events.Utilities;
using Vibify.Posts.Events.Features.PostCommentLikes;

namespace Vibify.Posts.Infrastructure.Features.PostCommentLikes.Extensions;

public static class PostCommentLikeEventRequestExtensions
{
	extension(PostCommentLikeEventRequest postCommentLike)
	{
		public string GetKey()
		{
			return CommonEventKeySelectorMessages.GetKey(postCommentLike.CommentId, postCommentLike.UserId);
		}
	}
}
