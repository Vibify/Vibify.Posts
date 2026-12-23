using Vibify.Posts.Domain.Features.Users.Utilities;

namespace Vibify.Posts.Domain.Features.Users.Exceptions;

public class UserAlreadyExistsException : ConflictException
{
	public UserAlreadyExistsException(UserId id)
		: base(UserExceptionErrorMessages.GetAlreadyExistsMessage(id))
	{
	}
}
