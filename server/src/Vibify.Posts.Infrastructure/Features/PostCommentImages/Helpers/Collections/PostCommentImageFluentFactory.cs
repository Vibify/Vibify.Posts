using Vibify.Posts.Domain.Features.PostCommentImages.Models.ValueObjects;
using Vibify.Posts.Infrastructure.Features.PostCommentImages.Abstractions;

namespace Vibify.Posts.Infrastructure.Features.PostCommentImages.Helpers.Collections;

internal class PostCommentImageFluentFactory : IPostCommentImageFluentFactory
{
	private readonly IMongoDbFluentHandlerFactory _fluentHandlerFactory;

	public PostCommentImageFluentFactory(IMongoDbFluentHandlerFactory fluentHandlerFactory)
	{
		_fluentHandlerFactory = fluentHandlerFactory;
	}

	public IPostCommentImageFluent Create(IAggregateFluent<PostCommentImage> fluent)
	{
		return new PostCommentImageFluent(_fluentHandlerFactory.Create<PostCommentImage, PostCommentImageId>(fluent));
	}
}
