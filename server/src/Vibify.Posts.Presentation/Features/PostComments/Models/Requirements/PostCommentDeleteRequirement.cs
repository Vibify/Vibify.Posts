using Vibify.Common.Domain.Features.AccessTokens.Models;
using Vibify.Common.Presentation.Features.Authorizations.Abstractions;
using Vibify.Posts.Presentation.Features.PostComments.Abstractions;
using Vibify.Posts.Presentation.Features.Posts.Abstractions;

namespace Vibify.Posts.Presentation.Features.PostComments.Models.Requirements;

public record PostCommentDeleteRequirement(string IdRouteKey, string CommentIdRouteKey, ICollection<Role> AllowedRoles) : IPostCommentOwnerRequirement, IPostOwnerRequirement, IRolesRequirement;
