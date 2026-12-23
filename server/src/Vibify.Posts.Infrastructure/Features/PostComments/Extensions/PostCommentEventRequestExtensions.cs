using Vibify.Common.Infrastructure.Features.Events.Utilities;
using Vibify.Posts.Events.Features.PostComments;

namespace Vibify.Posts.Infrastructure.Features.PostComments.Extensions;

public static class PostCommentEventRequestExtensions
{
	extension(PostCommentEventRequest postComment)
	{
		public string GetKey()
		{
			return CommonEventKeySelectorMessages.GetKey(postComment.CommentId);
		}
	}
}
