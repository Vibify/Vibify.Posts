namespace Vibify.Posts.Application.Features.Posts.Commands.Update;

public record UpdatePostCommandRequest(string Id, string Title, string Content) : ICommandRequest<UpdatePostCommandResponse>;
