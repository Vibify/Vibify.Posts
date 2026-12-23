using Vibify.Posts.Presentation.Features.PostComments.Abstractions;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Vibify.Posts.Presentation.Features.PostComments.Helpers;

[Authorize]
public class PostCommentHub : Hub<IPostCommentHubClient>;
