using Vibify.Posts.Domain.Features.PostLikes.Abstractions;
using Vibify.Posts.Tests.Features.PostLikes.Utilities;

namespace Vibify.Posts.Domain.Tests.Unit.Features.PostLikes.Utilities;

public abstract class BasePostLikeDomainQueryUnitTest : BasePostLikeQueryTest
{
	protected IPostQueryRepository Repository { get; }

	protected IUserQueryRepository UserRepository { get; }

	protected IPostLikeQueryRepository LikeRepository { get; }

	internal IPostLikeCollectionResponseFactory CollectionResponseFactory { get; }

	protected BasePostLikeDomainQueryUnitTest()
	{
		Repository = PostDomainMockFactory.CreateQueryRepository();
		UserRepository = UserDomainMockFactory.CreateQueryRepository();
		LikeRepository = PostLikeDomainMockFactory.CreateQueryRepository();
		CollectionResponseFactory = PostLikeDomainMockFactory.CreateCollectionResponseFactory();
	}
}
