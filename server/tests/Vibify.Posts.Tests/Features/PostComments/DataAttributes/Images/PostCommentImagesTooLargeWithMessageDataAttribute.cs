using Vibify.Common.Tests.Features.DataAttributes.FormFileCollections.TooLarge;
using Vibify.Posts.Domain.Features.PostCommentImages.Utilities;

namespace Vibify.Posts.Tests.Features.PostComments.DataAttributes.Images;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class PostCommentImagesTooLargeWithMessageDataAttribute : TooLargeFormFileCollectionWithMessageDataAttribute
{
	public PostCommentImagesTooLargeWithMessageDataAttribute()
		: base(PostCommentImageConfigurations.ImageMaxSize)
	{
	}
}
