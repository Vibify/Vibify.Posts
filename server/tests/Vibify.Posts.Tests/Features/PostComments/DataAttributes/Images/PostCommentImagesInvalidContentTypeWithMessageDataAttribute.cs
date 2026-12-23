using Vibify.Common.Tests.Features.DataAttributes.FormFileCollections.InvalidContentType;
using Vibify.Posts.Domain.Features.PostCommentImages.Utilities;

namespace Vibify.Posts.Tests.Features.PostComments.DataAttributes.Images;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class PostCommentImagesInvalidContentTypeWithMessageDataAttribute : InvalidContentTypeFormFileCollectionWithMessageDataAttribute
{
	public PostCommentImagesInvalidContentTypeWithMessageDataAttribute()
		: base(PostCommentImageConfigurations.ImageContentTypes)
	{
	}
}
