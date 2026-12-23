using Vibify.Posts.Domain.Features.PostImages.Models.ValueObjects;

namespace Vibify.Posts.Infrastructure.Features.PostImages.Abstractions;

public interface IPostImageFluent : IMongoDbFluent<PostImage, PostImageId>
{
	public IPostImageFluent Match(PostImageId filter);

	public IPostImageFluent Match(IEnumerable<PostImageId> filter);
}
