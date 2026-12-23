using Vibify.Common.Tests.Features.DataAttributes.FormFileCollections.InvalidContentType;
using Vibify.Posts.Domain.Features.PostImages.Utilities;

namespace Vibify.Posts.Tests.Features.Posts.DataAttributes.Images;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class PostImagesInvalidContentTypeWithMessageDataAttribute : InvalidContentTypeFormFileCollectionWithMessageDataAttribute
{
	public PostImagesInvalidContentTypeWithMessageDataAttribute()
		: base(PostImageConfigurations.ImageContentTypes)
	{
	}
}
