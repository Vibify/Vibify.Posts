using Vibify.Posts.Domain.Features.PostCommentLikes.Models.Requests;

namespace Vibify.Posts.Presentation.Features.PostCommentLikes.Abstractions;

public interface IPostCommentLikeHubClient
{
	public Task Added(PostCommentLikeAddedNotificationRequest request);

	public Task Deleted(PostCommentLikeDeletedNotificationRequest request);
}
