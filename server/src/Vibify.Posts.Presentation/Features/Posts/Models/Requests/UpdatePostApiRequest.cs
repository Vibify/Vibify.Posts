using Vibify.Posts.Presentation.Features.Posts.Models.Bodies;

namespace Vibify.Posts.Presentation.Features.Posts.Models.Requests;

public record UpdatePostApiRequest(
	[FromRoute] string Id,
	[FromBody] UpdatePostApiBody Body
);
