namespace Vibify.Posts.Application.Features.Posts.Queries.GetById;

public record GetPostByIdQueryRequest(string Id, string CurrentUserId) : IQueryRequest<GetPostByIdQueryResponse>, ICurrentUserableQueryRequest;
