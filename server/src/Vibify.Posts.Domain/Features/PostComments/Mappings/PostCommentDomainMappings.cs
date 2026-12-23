using Vibify.Posts.Domain.Features.PostCommentImages.Models.Requests;
using Vibify.Posts.Events.Features.PostCommentImages;
using Vibify.Posts.Events.Features.PostComments;
using Vibify.Posts.Events.Features.Posts;

namespace Vibify.Posts.Domain.Features.PostComments.Mappings;

internal class PostCommentDomainMappings : IRegister
{
	public void Register(TypeAdapterConfig config)
	{
		config.NewConfig<PostComment, PostCommentAddedEventRequest>()
			.ConstructUsing(src => new(
				src.Adapt<PostCommentEventRequest>(config)));

		config.NewConfig<PostComment, PostCommentUpdatedEventRequest>()
			.ConstructUsing(src => new(
				src.Adapt<PostCommentEventRequest>(config)));

		config.NewConfig<PostComment, PostCommentDeletedEventRequest>()
			.ConstructUsing(src => new(
				src.Adapt<PostCommentEventRequest>(config)));

		config.NewConfig<PostComment, PostCommentEventRequest>()
			.ConstructUsing(src => new(
				src.Id.Id.Id,
				src.Id.CommentId,
				src.UserId.Id,
				src.Content,
				src.Summary.Value,
				src.User.Adapt<UserEventRequest>(config)!,
				src.Post.Adapt<PostEventRequest>(config)!,
				src.PostCommentImages.Adapt<ICollection<PostCommentImageEventRequest>>(config),
				src.CreatedAtUtc,
				src.UpdatedAtUtc));

		config.NewConfig<PostComment, PostCommentNotificationRequest>()
			.ConstructUsing(src => new(
				src.Id.Id.Id,
				src.Id.CommentId,
				src.UserId.Id,
				src.Content,
				src.Summary.Value,
				src.User.Adapt<UserNotificationRequest>(config)!,
				src.Post.Adapt<PostNotificationRequest>(config)!,
				src.PostCommentImages.Adapt<ICollection<PostCommentImageNotificationRequest>>(config),
				src.CreatedAtUtc,
				src.UpdatedAtUtc));

		config.NewConfig<PostComment, PostCommentAddedNotificationRequest>()
			.ConstructUsing(src => new(
				src.Adapt<PostCommentNotificationRequest>(config)));

		config.NewConfig<PostComment, PostCommentUpdatedNotificationRequest>()
			.ConstructUsing(src => new(
				src.Adapt<PostCommentNotificationRequest>(config)));

		config.NewConfig<PostComment, PostCommentDeletedNotificationRequest>()
			.ConstructUsing(src => new(
				src.Adapt<PostCommentNotificationRequest>(config)));
	}
}
