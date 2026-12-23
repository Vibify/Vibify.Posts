using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

using Vibify.Posts.Presentation.Features.Posts.Abstractions;

namespace Vibify.Posts.Presentation.Features.Posts.Helpers;

[Authorize]
public class PostHub : Hub<IPostHubClient>;
