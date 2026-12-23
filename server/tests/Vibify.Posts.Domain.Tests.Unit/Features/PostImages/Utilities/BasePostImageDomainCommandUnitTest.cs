using Vibify.Common.Domain.Features.Guids.Abstractions;
using Vibify.Posts.Domain.Features.PostImages.Abstractions;
using Vibify.Posts.Domain.Tests.Features.PostImages.Utilities;
using Vibify.Posts.Tests.Features.PostImages.Utilities;

namespace Vibify.Posts.Domain.Tests.Unit.Features.PostImages.Utilities;

public abstract class BasePostImageDomainCommandUnitTest : BasePostImageCommandTest
{
	protected IPostImageFactory Factory { get; }

	protected IGuidProvider GuidProvider { get; }

	protected IDateTimeProvider DateTimeProvider { get; }

	protected IPostImageCommandRepository Repository { get; }

	protected BasePostImageDomainCommandUnitTest()
	{
		Factory = PostImageDomainMockFactory.CreateFactory();
		GuidProvider = DomainMockFactory.CreateGuidProvider();
		DateTimeProvider = DomainMockFactory.CreateDateTimeProvider();
		Repository = PostImageDomainMockFactory.CreateCommandRepository();
	}
}
