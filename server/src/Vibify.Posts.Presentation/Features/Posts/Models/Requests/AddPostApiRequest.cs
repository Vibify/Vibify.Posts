using Vibify.Posts.Presentation.Features.Posts.Models.Forms;

namespace Vibify.Posts.Presentation.Features.Posts.Models.Requests;

public record AddPostApiRequest(
	[UserIdFromClaim] string UserId,
	[FromForm(Name = "")] AddPostApiForm Form
);
