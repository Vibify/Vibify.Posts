using Vibify.Common.Tests.Features.DataAttributes.FormFileCollections.Jpeg;

namespace Vibify.Posts.Tests.Features.Posts.DataAttributes.Images;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class PostImagesJpegDataAttribute : JpegFormFileCollectionDataAttribute
{
}
