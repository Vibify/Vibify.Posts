using Vibify.Common.Tests.Features.DataAttributes.FormFileCollections.TooLarge;
using Vibify.Posts.Domain.Features.PostImages.Utilities;

namespace Vibify.Posts.Tests.Features.Posts.DataAttributes.Images;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class PostImagesTooLargeWithMessageDataAttribute : TooLargeFormFileCollectionWithMessageDataAttribute
{
	public PostImagesTooLargeWithMessageDataAttribute()
		: base(PostImageConfigurations.ImageMaxSize)
	{
	}
}
