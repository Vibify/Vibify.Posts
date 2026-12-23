using Vibify.Posts.Tests.Features.PostLikes.Assertions;
using Vibify.Posts.Tests.Features.Posts.Assertions;

namespace Vibify.Posts.Tests.Features.PostLikes.Assertions;

public static class PostLikeMatchAssertions
{
	extension(PostLike p)
	{
		public void ShouldSatisfy(PostLike postLike)
		{
			p.ShouldSatisfy(u => u.Matches(postLike));
		}
	}

	extension(ICollection<PostLike> p)
	{
		public void ShouldSatisfy(ICollection<PostLike> postLikes)
		{
			p.ShouldSatisfy(u => u.Matches(postLikes));
		}
	}
}
