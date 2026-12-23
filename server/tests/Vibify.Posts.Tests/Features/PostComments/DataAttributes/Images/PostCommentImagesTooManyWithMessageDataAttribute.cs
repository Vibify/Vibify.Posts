using Vibify.Common.Tests.Features.DataAttributes.FormFileCollections.TooMany;

namespace Vibify.Posts.Tests.Features.PostComments.DataAttributes.Images;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class PostCommentImagesTooManyWithMessageDataAttribute : TooManyFormFileCollectionWithMessageDataAttribute
{
	public PostCommentImagesTooManyWithMessageDataAttribute()
		: base(PostCommentConfigurations.ImagesMaxCount)
	{
	}
}
