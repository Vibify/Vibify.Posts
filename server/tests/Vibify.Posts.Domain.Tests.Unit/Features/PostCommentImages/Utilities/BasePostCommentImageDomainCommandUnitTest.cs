using Vibify.Common.Domain.Features.Guids.Abstractions;
using Vibify.Posts.Domain.Features.PostCommentImages.Abstractions;
using Vibify.Posts.Domain.Tests.Features.PostCommentImages.Utilities;
using Vibify.Posts.Tests.Features.PostCommentImages.Utilities;

namespace Vibify.Posts.Domain.Tests.Unit.Features.PostCommentImages.Utilities;

public abstract class BasePostCommentImageDomainCommandUnitTest : BasePostCommentImageCommandTest
{
	protected IGuidProvider GuidProvider { get; }

	protected IPostCommentImageFactory Factory { get; }

	protected IDateTimeProvider DateTimeProvider { get; }

	protected IPostCommentImageCommandRepository Repository { get; }

	protected BasePostCommentImageDomainCommandUnitTest()
	{
		GuidProvider = DomainMockFactory.CreateGuidProvider();
		Factory = PostCommentImageDomainMockFactory.CreateFactory();
		DateTimeProvider = DomainMockFactory.CreateDateTimeProvider();
		Repository = PostCommentImageDomainMockFactory.CreateCommandRepository();
	}
}
