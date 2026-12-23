using Vibify.Common.Tests.Features.DataAttributes.FormFileCollections.InvalidContentType;

namespace Vibify.Posts.Tests.Features.Posts.DataAttributes.Images;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class PostImagesInvalidContentTypeDataAttribute : InvalidContentTypeFormFileCollectionDataAttribute
{
}
