using Vibify.Posts.Domain.Features.Users.Utilities;

namespace Vibify.Posts.Domain.Features.Users.Exceptions;

public class UserNameAlreadyExistsException : ConflictException
{
	public UserNameAlreadyExistsException(Name name)
		: base(UserExceptionErrorMessages.GetNameAlreadyExistsMessage(name))
	{
	}
}
