using Vibify.Common.Tests.Features.Extensions;
using Vibify.Posts.Tests.Features.PostComments.Extensions;

namespace Vibify.Posts.Application.Tests.Features.PostComments.Extensions;

public static class PostCommentExtensions
{
	extension(PostComment postComment)
	{
		public string GetSummary(AddPostCommentCommandRequest request)
		{
			return postComment.GetSummary(request.Content, request.Images.GetUrlValues());
		}

		public string GetSummary(UpdatePostCommentCommandRequest request)
		{
			return postComment.GetSummary(request.Content);
		}
	}
}
