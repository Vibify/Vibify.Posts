namespace Vibify.Posts.Presentation.Tests.Features.PostLikes.Builders;

public class DeleteCurrentPostLikeApiRequestBuilderFactory
{
	public DeleteCurrentPostLikeApiRequestBuilder Create(PostLike postLike)
	{
		return new(postLike);
	}
}
