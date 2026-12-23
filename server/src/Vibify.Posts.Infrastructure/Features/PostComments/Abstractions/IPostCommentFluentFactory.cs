namespace Vibify.Posts.Infrastructure.Features.PostComments.Abstractions;

public interface IPostCommentFluentFactory
{
	public IPostCommentFluent Create(IAggregateFluent<PostComment> fluent);
}
