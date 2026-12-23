using Vibify.Posts.Domain.Features.PostLikes.Models.Requests;

namespace Vibify.Posts.Presentation.Features.PostLikes.Abstractions;

public interface IPostLikeHubClient
{
	public Task Added(PostLikeAddedNotificationRequest request);

	public Task Deleted(PostLikeDeletedNotificationRequest request);
}
