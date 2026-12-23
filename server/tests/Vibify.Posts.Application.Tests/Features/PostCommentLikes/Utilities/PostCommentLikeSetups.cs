using Vibify.Posts.Application.Features.PostCommentLikes.Models;
using Vibify.Posts.Domain.Features.PostCommentLikes.Models.Responses;
using Vibify.Posts.Domain.Features.PostCommentLikes.Models.ValueObjects;

namespace Vibify.Posts.Application.Tests.Features.PostCommentLikes.Utilities;

public static class PostCommentLikeSetups
{
	extension(IServiceScope serviceScope)
	{
		internal async Task<PostCommentLike?> GetByIdAsync(
			PostCommentLikeIdCommandResponse id,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				new PostCommentLikeId(
					new(
						new(id.Id),
						id.CommentId),
					new(id.UserId)),
				cancellationToken);
		}

		public async Task<PostCommentLike?> GetByIdAsync(
			AddPostCommentLikeCommandResponse response,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.Response,
				cancellationToken);
		}

		public async Task<PostCommentLikeResponse?> GetCacheByIdAsync(
			GetPostCommentLikeByIdQueryRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new PostCommentLikeId(new PostCommentId(new PostId(request.Id), request.CommentId), new UserId(request.UserId)), new UserId(request.CurrentUserId), cancellationToken);
		}
	}
}
