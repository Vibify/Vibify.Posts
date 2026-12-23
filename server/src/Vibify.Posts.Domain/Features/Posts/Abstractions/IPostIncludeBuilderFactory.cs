using Vibify.Posts.Domain.Features.Posts.Helpers;

namespace Vibify.Posts.Domain.Features.Posts.Abstractions;

public interface IPostIncludeBuilderFactory
{
	public PostIncludeBuilder Create();
}
