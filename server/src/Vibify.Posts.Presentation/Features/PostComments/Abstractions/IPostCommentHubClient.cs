using Vibify.Posts.Domain.Features.PostComments.Models.Requests;

namespace Vibify.Posts.Presentation.Features.PostComments.Abstractions;

public interface IPostCommentHubClient
{
	public Task Added(PostCommentAddedNotificationRequest request);

	public Task Updated(PostCommentUpdatedNotificationRequest request);

	public Task Deleted(PostCommentDeletedNotificationRequest request);
}
