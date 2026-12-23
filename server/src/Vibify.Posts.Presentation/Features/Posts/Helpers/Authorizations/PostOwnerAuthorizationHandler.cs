using Microsoft.AspNetCore.Authorization;

using Vibify.Common.Presentation.Features.Authorizations.Extensions;
using Vibify.Posts.Domain.Features.Posts.Abstractions;
using Vibify.Posts.Presentation.Features.Posts.Abstractions;

namespace Vibify.Posts.Presentation.Features.Posts.Helpers.Authorizations;

internal class PostOwnerAuthorizationHandler : AuthorizationHandler<IPostOwnerRequirement, HttpContext>
{
	private readonly IPostCommandRepository _repository;

	public PostOwnerAuthorizationHandler(IPostCommandRepository repository)
	{
		_repository = repository;
	}

	protected override async Task HandleRequirementAsync(
		AuthorizationHandlerContext context,
		IPostOwnerRequirement requirement,
		HttpContext resource)
	{
		var id = resource.GetRouteString(requirement.IdRouteKey);
		var userId = context.User.GetId();

		if (id.IsNullOrEmptyOrWhiteSpace() || userId.IsNullOrEmptyOrWhiteSpace())
		{
			context.Succeed(requirement);

			return;
		}

		var post = await _repository.GetByIdAsync(new(id!), resource.RequestAborted);

		if (post == null || post.IsOwnedByUser(new(userId!)))
		{
			context.Succeed(requirement);
		}
	}
}
