using Vibify.Posts.Domain.Features.PostLikes.Abstractions;
using Vibify.Posts.Domain.Features.PostLikes.Models.Requests;
using Vibify.Posts.Presentation.Features.PostLikes.Abstractions;

using Microsoft.AspNetCore.SignalR;

namespace Vibify.Posts.Presentation.Features.PostLikes.Helpers;

internal class PostLikeNotificationService : IPostLikeNotificationService
{
	private readonly IHubContext<PostLikeHub, IPostLikeHubClient> _hubContext;

	public PostLikeNotificationService(IHubContext<PostLikeHub, IPostLikeHubClient> hubContext)
	{
		_hubContext = hubContext;
	}

	public async Task AddedAsync(PostLikeAddedNotificationRequest request, CancellationToken cancellationToken)
	{
		await _hubContext.Clients.Users([request.PostLike.Post.UserId, request.PostLike.UserId]).Added(request);
	}

	public async Task DeletedAsync(PostLikeDeletedNotificationRequest request, CancellationToken cancellationToken)
	{
		await _hubContext.Clients.Users([request.PostLike.Post.UserId, request.PostLike.UserId]).Deleted(request);
	}
}
