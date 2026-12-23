using Microsoft.AspNetCore.Authorization;

using Vibify.Posts.Application.Features.PostComments.Commands.Add;
using Vibify.Posts.Application.Features.PostComments.Commands.Delete;
using Vibify.Posts.Application.Features.PostComments.Commands.Update;
using Vibify.Posts.Presentation.Features.PostComments.Models.Requests;
using Vibify.Posts.Presentation.Features.PostComments.Utilities;

namespace Vibify.Posts.Presentation.Features.PostComments.Controllers.v1;

[ApiController]
[ApiVersion(PostCommentRoutes.Version1)]
[Route(PostCommentRoutes.Resource)]
[EnableRateLimiting(RateLimiterPolicies.Default)]
public class PostCommentCommandController : ApiController
{
	private readonly IApplicationMapper _mapper;
	private readonly IApplicationSender _sender;

	public PostCommentCommandController(
		IApplicationMapper mapper,
		IApplicationSender sender)
	{
		_mapper = mapper;
		_sender = sender;
	}

	// POST: api/posts/5f0f2dd0-e957-4d72-8141-767a36fc6e95/comments
	[HttpPost(Name = PostCommentRouteNames.Add)]
	[Authorize]
	public async Task<ActionResult<AddPostCommentApiResponse>> AddAsync(
		AddPostCommentApiRequest request,
		CancellationToken cancellationToken)
	{
		var commandRequest = _mapper.Map<AddPostCommentCommandRequest>(request);
		var commandResponse = await _sender.SendAsync(commandRequest, cancellationToken);
		var response = _mapper.Map<AddPostCommentApiResponse>(commandResponse);

		return Created(response);
	}

	// PUT: api/posts/5f0f2dd0-e957-4d72-8141-767a36fc6e95/comments/5f0f2dd0-e957-4d72-8141-767a36fc6e95
	[HttpPut(PostCommentRoutes.Id, Name = PostCommentRouteNames.Update)]
	[Authorize(PostCommentAuthorizationPolicies.Update)]
	public async Task<ActionResult<UpdatePostCommentApiResponse>> UpdateAsync(
		UpdatePostCommentApiRequest request,
		CancellationToken cancellationToken)
	{
		var commandRequest = _mapper.Map<UpdatePostCommentCommandRequest>(request);
		var commandResponse = await _sender.SendAsync(commandRequest, cancellationToken);
		var response = _mapper.Map<UpdatePostCommentApiResponse>(commandResponse);

		return Ok(response);
	}

	// DELETE: api/posts/5f0f2dd0-e957-4d72-8141-767a36fc6e95/comments/5f0f2dd0-e957-4d72-8141-767a36fc6e95
	[HttpDelete(PostCommentRoutes.Id, Name = PostCommentRouteNames.Delete)]
	[Authorize(PostCommentAuthorizationPolicies.Delete)]
	public async Task<ActionResult> DeleteAsync(
		DeletePostCommentApiRequest request,
		CancellationToken cancellationToken)
	{
		var commandRequest = _mapper.Map<DeletePostCommentCommandRequest>(request);
		await _sender.SendAsync(commandRequest, cancellationToken);

		return NoContent();
	}
}
