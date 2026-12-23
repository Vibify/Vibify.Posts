using Vibify.Posts.Tests.Features.PostComments.Extensions;

namespace Vibify.Posts.Domain.Tests.Features.PostComments.Extensions;

public static class PostCommentExtensions
{
	extension(PostComment postComment)
	{
		public string GetSummary(AddPostCommentCommand command)
		{
			return postComment.GetSummary(command.Content, command.Images.GetUrlValues());
		}

		public string GetSummary(UpdatePostCommentCommand command)
		{
			return postComment.GetSummary(command.Content);
		}
	}
}
