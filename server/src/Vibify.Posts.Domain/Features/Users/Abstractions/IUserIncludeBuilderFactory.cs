using Vibify.Posts.Domain.Features.Users.Helpers;

namespace Vibify.Posts.Domain.Features.Users.Abstractions;

public interface IUserIncludeBuilderFactory
{
	public UserIncludeBuilder Create();
}
