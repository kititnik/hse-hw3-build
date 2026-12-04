using System.IO.Compression;
using FileAnalysis.Domain.Submissions;

namespace FileAnalysis.Tests;

public class BuildAnalyzerTests
{
    private readonly BuildAnalyzer _analyzer = new([".cs"]);

    [Fact]
    public void Analyze_EmptyFile_ShouldFail()
    {
        var (isSuccessful, _) = _analyzer.Analyze("hw.zip", new MemoryStream());

        Assert.False(isSuccessful);
    }

    [Fact]
    public void Analyze_ArchiveWithoutSources_ShouldFail()
    {
        var (isSuccessful, _) = _analyzer.Analyze("hw.zip", CreateArchive("README.md"));

        Assert.False(isSuccessful);
    }

    [Fact]
    public void Analyze_ArchiveWithSources_ShouldPass()
    {
        var (isSuccessful, _) = _analyzer.Analyze("hw.zip", CreateArchive("README.md", "src/Program.cs"));

        Assert.True(isSuccessful);
    }

    private static MemoryStream CreateArchive(params string[] entries)
    {
        var stream = new MemoryStream();
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var entry in entries)
                archive.CreateEntry(entry);
        }

        stream.Position = 0;
        return stream;
    }
}
