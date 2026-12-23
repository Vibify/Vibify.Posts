using Vibify.Posts.Domain.Features.PostCommentLikes.Abstractions;

namespace Vibify.Posts.Application.Tests.Features.PostCommentLikes.Utilities;

public static class PostCommentLikeApplicationMockFactory
{
	public static IPostCommentLikeCommandService CreateCommandService()
	{
		return Mocker.Mock<IPostCommentLikeCommandService>();
	}

	public static IPostCommentLikeQueryService CreateQueryService()
	{
		return Mocker.Mock<IPostCommentLikeQueryService>();
	}
}
