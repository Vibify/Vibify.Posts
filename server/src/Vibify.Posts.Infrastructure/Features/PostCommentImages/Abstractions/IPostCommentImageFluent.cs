using Vibify.Posts.Domain.Features.PostCommentImages.Models.ValueObjects;

namespace Vibify.Posts.Infrastructure.Features.PostCommentImages.Abstractions;

public interface IPostCommentImageFluent : IMongoDbFluent<PostCommentImage, PostCommentImageId>
{
	public IPostCommentImageFluent Match(PostCommentImageId filter);

	public IPostCommentImageFluent Match(IEnumerable<PostCommentImageId> filter);
}
