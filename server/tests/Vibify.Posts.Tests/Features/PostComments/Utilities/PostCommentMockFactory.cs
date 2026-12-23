using Vibify.Common.Domain.Features.ValueObjects.Models;
using Vibify.Posts.Domain.Features.PostComments.Abstractions;
using Vibify.Posts.Domain.Features.PostComments.Helpers;
using Vibify.Posts.Tests.Features.PostComments.Extensions;

namespace Vibify.Posts.Tests.Features.PostComments.Utilities;

public static class PostCommentMockFactory
{
	public static IPostCommentIncludeBuilderFactory CreateIncludeBuilderFactory()
	{
		return new PostCommentIncludeBuilderFactory(new PostCommentIncludeDescriptorFactory());
	}

	public static IPostCommentSummarizer CreateSummarizer()
	{
		var summarizer = Mocker.Mock<IPostCommentSummarizer>();

		summarizer
			.SummarizeAsync(Matcher.Any<PostComment>(), Matcher.Any<CancellationToken>())
			.ReturnsTaskResponse<Summary, PostComment>(postComment => new(postComment.GetSummary()));

		return summarizer;
	}
}
