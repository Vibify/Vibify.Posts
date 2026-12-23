using Vibify.Posts.Domain.Features.PostImages.Models.ValueObjects;
using Vibify.Posts.Infrastructure.Features.PostImages.Abstractions;

namespace Vibify.Posts.Infrastructure.Features.PostImages.Helpers.Collections;

internal class PostImageFluentFactory : IPostImageFluentFactory
{
	private readonly IMongoDbFluentHandlerFactory _fluentHandlerFactory;

	public PostImageFluentFactory(IMongoDbFluentHandlerFactory fluentHandlerFactory)
	{
		_fluentHandlerFactory = fluentHandlerFactory;
	}

	public IPostImageFluent Create(IAggregateFluent<PostImage> fluent)
	{
		return new PostImageFluent(_fluentHandlerFactory.Create<PostImage, PostImageId>(fluent));
	}
}
