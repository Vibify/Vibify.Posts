using Vibify.Common.Tests.Features.DataAttributes.FormFileCollections.Webp;

namespace Vibify.Posts.Tests.Features.Posts.DataAttributes.Images;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class PostImagesWebpDataAttribute : WebpFormFileCollectionDataAttribute
{
}
