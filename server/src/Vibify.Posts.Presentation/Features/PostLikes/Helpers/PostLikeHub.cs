using Vibify.Posts.Presentation.Features.PostLikes.Abstractions;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Vibify.Posts.Presentation.Features.PostLikes.Helpers;

[Authorize]
public class PostLikeHub : Hub<IPostLikeHubClient>;
