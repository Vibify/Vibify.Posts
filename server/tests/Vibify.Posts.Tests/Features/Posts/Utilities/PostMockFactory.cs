using Vibify.Common.Domain.Features.ValueObjects.Models;
using Vibify.Posts.Domain.Features.Posts.Abstractions;
using Vibify.Posts.Domain.Features.Posts.Helpers;
using Vibify.Posts.Tests.Features.Posts.Extensions;

namespace Vibify.Posts.Tests.Features.Posts.Utilities;

public static class PostMockFactory
{
	public static IPostIncludeBuilderFactory CreateIncludeBuilderFactory()
	{
		return new PostIncludeBuilderFactory(new PostIncludeDescriptorFactory());
	}

	public static IPostSummarizer CreateSummarizer()
	{
		var summarizer = Mocker.Mock<IPostSummarizer>();

		summarizer
			.SummarizeAsync(Matcher.Any<Post>(), Matcher.Any<CancellationToken>())
			.ReturnsTaskResponse<Summary, Post>(post => new(post.GetSummary()));

		return summarizer;
	}
}
