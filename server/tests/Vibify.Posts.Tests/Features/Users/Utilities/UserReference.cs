using Vibify.Posts.Domain.Features.PostCommentLikes.Extensions;
using Vibify.Posts.Domain.Features.PostComments.Extensions;
using Vibify.Posts.Domain.Features.PostLikes.Extensions;
using Vibify.Posts.Domain.Features.Posts.Extensions;

namespace Vibify.Posts.Tests.Features.Users.Utilities;

public static class UserReference
{
	extension(ICollection<User> users)
	{
		public User FirstNot(User user)
		{
			return users.First(u => u.Id != user.Id);
		}
	}

	extension(User? user)
	{
		public User? SetPosts()
		{
			user?.Posts.AddUser(user);

			return user;
		}

		public User? SetPostLikes()
		{
			user?.PostLikes.AddUser(user).SetPost();

			return user;
		}

		public User? SetPostComments()
		{
			user?.PostComments.AddUser(user).SetPost();

			return user;
		}

		public User? SetPostCommentLikes()
		{
			user?.PostCommentLikes.AddUser(user).SetPostComment();

			return user;
		}
	}
}
