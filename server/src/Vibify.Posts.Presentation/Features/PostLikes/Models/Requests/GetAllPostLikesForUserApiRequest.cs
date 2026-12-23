using Vibify.Posts.Domain.Features.PostLikes.Models.Requests;
using Vibify.Posts.Presentation.Features.PostLikes.Utilities;

namespace Vibify.Posts.Presentation.Features.PostLikes.Models.Requests;

public record GetAllPostLikesForUserApiRequest(
	[FromRoute] string UserId,
	[UserIdFromClaim] string CurrentUserId,
	[FromQuery] CommonSortOrder SortOrder = CommonDefaultValues.SortOrder,
	[FromQuery] PostLikesForUserSortTerm SortTerm = PostLikeDefaultValues.SortTermForUser,
	[FromQuery] int Page = PostLikeDefaultValues.Page,
	[FromQuery] int PageSize = PostLikeDefaultValues.PageSize) : ISortableApiRequest<PostLikesForUserSortTerm>, IPaginatableApiRequest, ICurrentUserableApiRequest;
