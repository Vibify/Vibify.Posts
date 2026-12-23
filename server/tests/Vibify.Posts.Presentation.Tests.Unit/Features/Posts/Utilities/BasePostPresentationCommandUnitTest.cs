using Vibify.Posts.Tests.Features.Posts.Utilities;
namespace Vibify.Posts.Presentation.Tests.Unit.Features.Posts.Utilities;

public abstract class BasePostPresentationCommandUnitTest : BasePostCommandTest
{
	protected IApplicationSender Sender { get; }

	protected IApplicationMapper Mapper { get; }

	protected BasePostPresentationCommandUnitTest()
	{
		Sender = MockFactory.CreateApplicationSender();
		Mapper = MockFactory.CreateMapper(PostsPresentationReference.Assembly);
	}
}
