using Vibify.Common.Tests.Features.DataAttributes.FormFileCollections.Webp;

namespace Vibify.Posts.Tests.Features.PostComments.DataAttributes.Images;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class PostCommentImagesWebpDataAttribute : WebpFormFileCollectionDataAttribute
{
}
