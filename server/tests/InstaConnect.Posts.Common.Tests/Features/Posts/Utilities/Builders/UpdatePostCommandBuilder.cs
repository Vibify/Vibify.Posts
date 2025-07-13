using InstaConnect.Common.Tests.Utilities;
using InstaConnect.Common.Tests.Utilities.Builders;
using InstaConnect.Posts.Application.Features.Posts.Commands.Add;
using InstaConnect.Posts.Application.Features.Posts.Commands.Update;
using InstaConnect.Posts.Common.Tests.Features.Users.Utilities;

namespace InstaConnect.Posts.Common.Tests.Features.Posts.Utilities.Builders;

public class UpdatePostCommandBuilder
{
    private readonly ObjectBuilder<UpdatePostCommand> _objectBuilder;

    public UpdatePostCommandBuilder()
    {
        _objectBuilder = ObjectBuilderFactory.Build<UpdatePostCommand>();

        WithId(PostDataFaker.GetId());
        WithUserId(UserDataFaker.GetId());
        WithTitle(PostDataFaker.GetTitle());
        WithContent(PostDataFaker.GetContent());
    }

    public UpdatePostCommandBuilder(Post post)
    {
        _objectBuilder = ObjectBuilderFactory.Build<UpdatePostCommand>();

        WithId(post.Id);
        WithUserId(post.UserId);
        WithTitle(post.Title);
        WithContent(post.Content);
    }

    public UpdatePostCommandBuilder WithId(string id)
    {
        _objectBuilder.With(p => p.Id, id);

        return this;
    }

    public UpdatePostCommandBuilder WithUserId(string userId)
    {
        _objectBuilder.With(p => p.CurrentUserId, userId);

        return this;
    }

    public UpdatePostCommandBuilder WithTitle(string title)
    {
        _objectBuilder.With(p => p.Title, title);

        return this;
    }

    public UpdatePostCommandBuilder WithContent(string content)
    {
        _objectBuilder.With(p => p.Content, content);

        return this;
    }

    public UpdatePostCommand Create()
    {
        return _objectBuilder.Create();
    }
}
