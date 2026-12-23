using Vibify.Common.Tests.Features.DataAttributes.FormFileCollections.WebpDifferentCase;

namespace Vibify.Posts.Tests.Features.Posts.DataAttributes.Images;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class PostImagesWebpDifferentCaseDataAttribute : WebpDifferentCaseFormFileCollectionDataAttribute
{
}
