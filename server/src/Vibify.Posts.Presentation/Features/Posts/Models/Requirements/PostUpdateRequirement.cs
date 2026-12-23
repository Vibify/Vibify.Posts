using Vibify.Posts.Presentation.Features.Posts.Abstractions;

namespace Vibify.Posts.Presentation.Features.Posts.Models.Requirements;

public record PostUpdateRequirement(string IdRouteKey) : IPostOwnerRequirement;
