using Vibify.Posts.Presentation.Features.PostComments.Models.Bodies;

namespace Vibify.Posts.Presentation.Features.PostComments.Models.Requests;

public record UpdatePostCommentApiRequest(
	[FromRoute] string Id,
	[FromRoute] string CommentId,
	[FromBody] UpdatePostCommentApiBody Body
);
