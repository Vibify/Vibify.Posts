using Vibify.Posts.Domain.Features.Posts.Models.Requests;

namespace Vibify.Posts.Presentation.Features.Posts.Abstractions;

public interface IPostHubClient
{
	public Task Added(PostAddedNotificationRequest request);

	public Task Updated(PostUpdatedNotificationRequest request);

	public Task Deleted(PostDeletedNotificationRequest request);
}
