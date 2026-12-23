using Vibify.Posts.Tests.Features.PostCommentLikes.Assertions;
using Vibify.Posts.Tests.Features.PostComments.Assertions;
using Vibify.Posts.Tests.Features.PostLikes.Assertions;
using Vibify.Posts.Tests.Features.Posts.Assertions;

namespace Vibify.Posts.Tests.Features.PostCommentLikes.Assertions;

public static class PostCommentLikeMatchAssertions
{
	extension(PostCommentLike p)
	{
		public void ShouldSatisfy(PostCommentLike postCommentLike)
		{
			p.ShouldSatisfy(u => u.Matches(postCommentLike));
		}
	}

	extension(ICollection<PostCommentLike> p)
	{
		public void ShouldSatisfy(ICollection<PostCommentLike> postCommentLikes)
		{
			p.ShouldSatisfy(u => u.Matches(postCommentLikes));
		}
	}
}
