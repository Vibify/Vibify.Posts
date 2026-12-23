using Vibify.Common.Application.Features.Requests.Abstractions;
using Vibify.Common.Domain.Features.Mappers.Abstractions;
using Vibify.Posts.Infrastructure.Features.Common.Extensions;
using Vibify.Posts.Tests.Features.Users.Utilities;

namespace Vibify.Posts.Infrastructure.Tests.Unit.Features.Users.Utilities;

public abstract class BaseUserInfrastructureEventHandlerUnitTest : BaseUserCommandTest
{
	protected IApplicationSender Sender { get; }

	protected IApplicationMapper Mapper { get; }

	protected BaseUserInfrastructureEventHandlerUnitTest()
	{
		Sender = MockFactory.CreateApplicationSender();
		Mapper = MockFactory.CreateMapper(PostsInfrastructureReference.Assembly);
	}
}
