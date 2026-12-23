using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

using Vibify.Posts.Presentation.Features.PostCommentLikes.Abstractions;

namespace Vibify.Posts.Presentation.Features.PostCommentLikes.Helpers;

[Authorize]
public class PostCommentLikeHub : Hub<IPostCommentLikeHubClient>;
