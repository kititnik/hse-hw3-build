using FileStoring.Application;
using FileStoring.Domain.Artifacts;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace FileStoring.Tests;

public class ArtifactServiceTests
{
    private readonly IArtifactRepository _repository = Substitute.For<IArtifactRepository>();
    private readonly IFileStore _fileStore = Substitute.For<IFileStore>();

    [Fact]
    public async Task UploadAsync_RepositoryFails_ShouldDeleteFile()
    {
        _repository.AddAsync(default!, default).ThrowsAsyncForAnyArgs(new InvalidOperationException());
        var service = new ArtifactService(_repository, _fileStore);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.UploadAsync("hw.zip", Stream.Null, CancellationToken.None));

        await _fileStore.ReceivedWithAnyArgs(1).DeleteAsync(default, default);
    }
}
