namespace Vibify.Posts.Tests.Features.PostComments.Utilities;

public abstract class BasePostCommentWebCommandTest : BasePostCommentWebTest
{
	protected BasePostCommentWebCommandTest(PostsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
	}
}
