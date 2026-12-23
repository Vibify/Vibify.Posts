namespace Vibify.Posts.Infrastructure.Tests.Features.PostComments.Builders;

public class PostCommentsForUserFilterQueryBuilderFactory
{
	public PostCommentsForUserFilterQueryBuilder Create(PostComment postComment)
	{
		return new(postComment);
	}
}
