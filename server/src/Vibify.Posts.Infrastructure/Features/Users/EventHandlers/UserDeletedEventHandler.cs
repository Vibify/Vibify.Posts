using MassTransit;

using Vibify.Common.Application.Features.Requests.Abstractions;
using Vibify.Common.Infrastructure.Features.Events.Abstractions;
using Vibify.Identity.Events.Features.Users;
using Vibify.Posts.Application.Features.Users.Commands.Delete;

namespace Vibify.Posts.Infrastructure.Features.Users.EventHandlers;

public class UserDeletedEventHandler : IEventHandler<UserDeletedEventRequest>
{
	private readonly IApplicationMapper _mapper;
	private readonly IApplicationSender _sender;

	public UserDeletedEventHandler(
		IApplicationMapper mapper,
		IApplicationSender sender)
	{
		_mapper = mapper;
		_sender = sender;
	}

	public async Task Consume(ConsumeContext<UserDeletedEventRequest> context)
	{
		var request = _mapper.Map<DeleteUserCommandRequest>(context.Message);
		await _sender.SendAsync(request, context.CancellationToken);
	}
}
