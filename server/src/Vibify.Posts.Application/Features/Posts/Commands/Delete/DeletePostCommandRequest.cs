namespace Vibify.Posts.Application.Features.Posts.Commands.Delete;

public record DeletePostCommandRequest(string Id) : ICommandRequest;
