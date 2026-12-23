using Vibify.Common.Tests.Features.DataAttributes.FormFileCollections.InvalidContentType;

namespace Vibify.Posts.Tests.Features.PostComments.DataAttributes.Images;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class PostCommentImagesInvalidContentTypeDataAttribute : InvalidContentTypeFormFileCollectionDataAttribute
{
}
