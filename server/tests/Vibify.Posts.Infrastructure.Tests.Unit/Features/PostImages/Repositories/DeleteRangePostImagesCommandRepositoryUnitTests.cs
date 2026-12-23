using Vibify.Posts.Infrastructure.Tests.Features.PostImages.Assertions;

namespace Vibify.Posts.Infrastructure.Tests.Unit.Features.PostImages.Repositories;

public class DeleteRangePostImagesCommandRepositoryUnitTests : BasePostImageInfrastructureCommandUnitTest
{
	private readonly PostImageCommandRepository _repository;

	public DeleteRangePostImagesCommandRepositoryUnitTests()
	{
		_repository = new(Collection);
	}

	[Fact]
	public async Task DeleteRangeAsync_ShouldCallTheCollectionDeleteRangeAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.DeleteRangeAsync(PostImages, CancellationToken);

		// Assert
		await Collection.ShouldHaveReceivedOneDeleteRangeAsync(PostImages, CancellationToken);
	}
}
