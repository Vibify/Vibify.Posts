using Vibify.Posts.Presentation.Features.PostComments.Models.Forms;

namespace Vibify.Posts.Presentation.Features.PostComments.Models.Requests;

public record AddPostCommentApiRequest(
	[FromRoute] string Id,
	[UserIdFromClaim] string UserId,
	[FromForm(Name = "")] AddPostCommentApiForm Form
);
