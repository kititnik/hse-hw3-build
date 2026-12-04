using FileAnalysis.Application;
using FileAnalysis.Domain.Submissions;
using NSubstitute;

namespace FileAnalysis.Tests;

public class SubmissionServiceTests
{
    private readonly ISubmissionRepository _repository = Substitute.For<ISubmissionRepository>();
    private readonly IArtifactClient _artifactClient = Substitute.For<IArtifactClient>();

    [Fact]
    public async Task SubmitAsync_ArtifactNotFound_ShouldReturnNull()
    {
        var service = new SubmissionService(_repository, _artifactClient, new BuildAnalyzer([".cs"]));

        var result = await service.SubmitAsync("Ivan", "hw-3", Guid.NewGuid(), CancellationToken.None);

        Assert.Null(result);
        await _repository.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
    }
}
