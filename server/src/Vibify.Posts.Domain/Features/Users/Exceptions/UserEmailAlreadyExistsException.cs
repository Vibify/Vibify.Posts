using Vibify.Posts.Domain.Features.Users.Utilities;

namespace Vibify.Posts.Domain.Features.Users.Exceptions;

public class UserEmailAlreadyExistsException : ConflictException
{
	public UserEmailAlreadyExistsException(Email email)
		: base(UserExceptionErrorMessages.GetEmailAlreadyExistsMessage(email))
	{
	}
}
