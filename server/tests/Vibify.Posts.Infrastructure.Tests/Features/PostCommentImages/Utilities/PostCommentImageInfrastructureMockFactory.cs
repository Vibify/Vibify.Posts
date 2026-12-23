using Vibify.Posts.Infrastructure.Features.PostCommentImages.Abstractions;

namespace Vibify.Posts.Infrastructure.Tests.Features.PostCommentImages.Utilities;

public static class PostCommentImageInfrastructureMockFactory
{
	public static IPostCommentImageCollection CreateCollection()
	{
		return Mocker.Mock<IPostCommentImageCollection>();
	}

	public static IPostCommentImageFluent CreateFluent()
	{
		return Mocker.Mock<IPostCommentImageFluent>();
	}
}
