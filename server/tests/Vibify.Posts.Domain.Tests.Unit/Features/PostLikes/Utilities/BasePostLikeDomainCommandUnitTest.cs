using Vibify.Common.Domain.Features.Mappers.Abstractions;
using Vibify.Common.Events.Features.Events.Abstractions;
using Vibify.Posts.Domain.Features.Common.Extensions;
using Vibify.Posts.Domain.Features.PostLikes.Abstractions;
using Vibify.Posts.Tests.Features.PostLikes.Utilities;

namespace Vibify.Posts.Domain.Tests.Unit.Features.PostLikes.Utilities;

public abstract class BasePostLikeDomainCommandUnitTest : BasePostLikeCommandTest
{
	protected IPostLikeFactory Factory { get; }

	protected IApplicationMapper Mapper { get; }

	protected IEventPublisher EventPublisher { get; }

	protected IPostCommandRepository Repository { get; }

	protected IDateTimeProvider DateTimeProvider { get; }

	protected IUserCommandRepository UserRepository { get; }

	protected IPostLikeCommandRepository LikeRepository { get; }

	protected IPostIncludeBuilderFactory IncludeBuilderFactory { get; }

	protected IPostLikeNotificationService NotificationService { get; }

	protected IPostLikeIncludeBuilderFactory LikeIncludeBuilderFactory { get; }

	protected BasePostLikeDomainCommandUnitTest()
	{
		Factory = PostLikeDomainMockFactory.CreateFactory();
		Mapper = MockFactory.CreateMapper(PostsDomainReference.Assembly);
		EventPublisher = DomainMockFactory.CreateEventPublisher();
		Repository = PostDomainMockFactory.CreateCommandRepository();
		DateTimeProvider = DomainMockFactory.CreateDateTimeProvider();
		UserRepository = UserDomainMockFactory.CreateCommandRepository();
		LikeRepository = PostLikeDomainMockFactory.CreateCommandRepository();
		IncludeBuilderFactory = PostMockFactory.CreateIncludeBuilderFactory();
		NotificationService = PostLikeDomainMockFactory.CreateNotificationService();
		LikeIncludeBuilderFactory = PostLikeDomainMockFactory.CreateIncludeBuilderFactory();
	}
}
