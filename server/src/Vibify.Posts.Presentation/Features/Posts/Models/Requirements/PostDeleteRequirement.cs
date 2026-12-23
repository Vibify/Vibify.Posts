using Vibify.Common.Domain.Features.AccessTokens.Models;
using Vibify.Common.Presentation.Features.Authorizations.Abstractions;
using Vibify.Posts.Presentation.Features.Posts.Abstractions;

namespace Vibify.Posts.Presentation.Features.Posts.Models.Requirements;

public record PostDeleteRequirement(string IdRouteKey, ICollection<Role> AllowedRoles) : IPostOwnerRequirement, IRolesRequirement;
