using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

using Vibify.Posts.Presentation.Features.PostLikes.Abstractions;

namespace Vibify.Posts.Presentation.Features.PostLikes.Helpers;

[Authorize]
public class PostLikeHub : Hub<IPostLikeHubClient>;
