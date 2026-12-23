using Vibify.Posts.Presentation.Features.PostComments.Abstractions;

namespace Vibify.Posts.Presentation.Features.PostComments.Models.Requirements;

public record PostCommentUpdateRequirement(string IdRouteKey, string CommentIdRouteKey) : IPostCommentOwnerRequirement;
