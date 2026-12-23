using Vibify.Common.Domain.Features.Guids.Abstractions;
using Vibify.Common.Domain.Features.Images.Abstractions;
using Vibify.Common.Domain.Features.Mappers.Abstractions;
using Vibify.Common.Events.Features.Events.Abstractions;
using Vibify.Posts.Domain.Features.Common.Extensions;
using Vibify.Posts.Domain.Features.PostCommentImages.Abstractions;
using Vibify.Posts.Domain.Features.PostComments.Abstractions;
using Vibify.Posts.Domain.Tests.Features.PostCommentImages.Utilities;
using Vibify.Posts.Tests.Features.PostComments.Utilities;

namespace Vibify.Posts.Domain.Tests.Unit.Features.PostComments.Utilities;

public abstract class BasePostCommentDomainCommandUnitTest : BasePostCommentCommandTest
{
	protected IApplicationMapper Mapper { get; }

	protected IGuidProvider GuidProvider { get; }

	protected IImageHandler ImageHandler { get; }

	protected IPostCommentFactory Factory { get; }

	protected IEventPublisher EventPublisher { get; }

	protected IPostCommandRepository Repository { get; }

	protected IDateTimeProvider DateTimeProvider { get; }

	protected IUserCommandRepository UserRepository { get; }

	protected IPostCommentSummarizer CommentSummarizer { get; }

	protected IPostCommentImageFactory CommentImageFactory { get; }

	protected IPostCommentCommandRepository CommentRepository { get; }

	protected IPostIncludeBuilderFactory IncludeBuilderFactory { get; }

	protected IPostCommentNotificationService NotificationService { get; }

	protected IPostCommentImageCommandRepository CommentImageRepository { get; }

	protected IPostCommentIncludeBuilderFactory CommentIncludeBuilderFactory { get; }

	protected BasePostCommentDomainCommandUnitTest()
	{
		Mapper = MockFactory.CreateMapper(PostsDomainReference.Assembly);
		GuidProvider = DomainMockFactory.CreateGuidProvider();
		ImageHandler = MockFactory.CreateImageHandler();
		Factory = PostCommentDomainMockFactory.CreateFactory();
		EventPublisher = DomainMockFactory.CreateEventPublisher();
		Repository = PostDomainMockFactory.CreateCommandRepository();
		DateTimeProvider = DomainMockFactory.CreateDateTimeProvider();
		UserRepository = UserDomainMockFactory.CreateCommandRepository();
		CommentSummarizer = PostCommentMockFactory.CreateSummarizer();
		CommentImageFactory = PostCommentImageDomainMockFactory.CreateFactory();
		CommentRepository = PostCommentDomainMockFactory.CreateCommandRepository();
		IncludeBuilderFactory = PostMockFactory.CreateIncludeBuilderFactory();
		NotificationService = PostCommentDomainMockFactory.CreateNotificationService();
		CommentImageRepository = PostCommentImageDomainMockFactory.CreateCommandRepository();
		CommentIncludeBuilderFactory = PostCommentDomainMockFactory.CreateIncludeBuilderFactory();
	}
}
