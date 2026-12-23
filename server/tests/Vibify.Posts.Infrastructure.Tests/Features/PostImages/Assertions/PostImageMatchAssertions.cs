using Vibify.Posts.Domain.Features.PostImages.Models.ValueObjects;
using Vibify.Posts.Infrastructure.Tests.Features.PostImages.Utilities;

namespace Vibify.Posts.Infrastructure.Tests.Features.PostImages.Assertions;

public static class PostImageMatchAssertions
{
	extension(PostImage response)
	{
		public void ShouldSatisfy(PostImageId id, PostImage postImage)
		{
			response.ShouldSatisfy(p => p.Matches(id, postImage));
		}
	}

	extension(ICollection<PostImage> response)
	{
		public void ShouldSatisfy(ICollection<PostImageId> ids, ICollection<PostImage> postImages)
		{
			response.ShouldSatisfy(p => p.Matches(ids, postImages));
		}
	}
}
