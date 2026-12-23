using Vibify.Posts.Infrastructure.Features.PostImages.Abstractions;

namespace Vibify.Posts.Infrastructure.Tests.Features.PostImages.Utilities;

public static class PostImageInfrastructureMockFactory
{
	public static IPostImageCollection CreateCollection()
	{
		return Mocker.Mock<IPostImageCollection>();
	}

	public static IPostImageFluent CreateFluent()
	{
		return Mocker.Mock<IPostImageFluent>();
	}
}
