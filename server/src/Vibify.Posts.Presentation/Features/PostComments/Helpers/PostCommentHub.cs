using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

using Vibify.Posts.Presentation.Features.PostComments.Abstractions;

namespace Vibify.Posts.Presentation.Features.PostComments.Helpers;

[Authorize]
public class PostCommentHub : Hub<IPostCommentHubClient>;
