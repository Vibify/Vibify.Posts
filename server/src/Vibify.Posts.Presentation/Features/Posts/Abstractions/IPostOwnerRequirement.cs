using Microsoft.AspNetCore.Authorization;

namespace Vibify.Posts.Presentation.Features.Posts.Abstractions;

public interface IPostOwnerRequirement : IAuthorizationRequirement
{
	public string IdRouteKey { get; }
}
