using FileStoring.Domain.Artifacts;

namespace FileStoring.Tests;

public class ArtifactTests
{
    [Fact]
    public void Constructor_NegativeSize_ShouldThrow()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Artifact(Guid.NewGuid(), "hw.zip", -1, DateTimeOffset.UtcNow));
    }

    [Fact]
    public void Constructor_FileNameWithPath_ShouldKeepOnlyName()
    {
        var artifact = new Artifact(Guid.NewGuid(), "../../hw.zip", 0, DateTimeOffset.UtcNow);

        Assert.Equal("hw.zip", artifact.FileName);
    }
}
