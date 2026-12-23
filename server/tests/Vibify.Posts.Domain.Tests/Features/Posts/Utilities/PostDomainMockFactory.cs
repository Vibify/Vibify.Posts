using Vibify.Common.Infrastructure.Features.Databases.Helpers;
using Vibify.Posts.Domain.Features.Posts.Helpers;

namespace Vibify.Posts.Domain.Tests.Features.Posts.Utilities;

public static class PostDomainMockFactory
{
	public static IPostFactory CreateFactory()
	{
		return Mocker.Mock<IPostFactory>();
	}

	public static IPostCollectionResponseFactory CreateCollectionResponseFactory()
	{
		return new PostCollectionResponseFactory(new Paginator());
	}

	public static IPostCommandRepository CreateCommandRepository()
	{
		return Mocker.Mock<IPostCommandRepository>();
	}

	public static IPostQueryRepository CreateQueryRepository()
	{
		return Mocker.Mock<IPostQueryRepository>();
	}

	public static IPostNotificationService CreateNotificationService()
	{
		return Mocker.Mock<IPostNotificationService>();
	}
}
