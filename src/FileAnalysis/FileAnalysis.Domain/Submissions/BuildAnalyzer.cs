using System.IO.Compression;

namespace FileAnalysis.Domain.Submissions;

public sealed class BuildAnalyzer
{
    private readonly HashSet<string> _sourceExtensions;

    public BuildAnalyzer(IEnumerable<string> sourceExtensions)
    {
        ArgumentNullException.ThrowIfNull(sourceExtensions);

        _sourceExtensions = new HashSet<string>(sourceExtensions, StringComparer.OrdinalIgnoreCase);
        if (_sourceExtensions.Count == 0)
            throw new ArgumentException("Source extensions must not be empty.", nameof(sourceExtensions));
    }

    public (bool IsSuccessful, string Details) Analyze(string fileName, Stream content)
    {
        ArgumentNullException.ThrowIfNull(fileName);
        ArgumentNullException.ThrowIfNull(content);

        if (content.Length == 0)
            return (false, "File is empty.");

        if (!Path.GetExtension(fileName).Equals(".zip", StringComparison.OrdinalIgnoreCase))
            return IsSourceFile(fileName)
                ? (true, "File is a source file.")
                : (false, "File is neither a zip archive nor a source file.");

        try
        {
            using var archive = new ZipArchive(content, ZipArchiveMode.Read, leaveOpen: true);
            var sourceFiles = archive.Entries.Count(entry => IsSourceFile(entry.Name));

            return sourceFiles > 0
                ? (true, $"Archive contains {sourceFiles} source files.")
                : (false, "Archive does not contain source files.");
        }
        catch (InvalidDataException)
        {
            return (false, "Archive is corrupted.");
        }
    }

    private bool IsSourceFile(string fileName)
    {
        return _sourceExtensions.Contains(Path.GetExtension(fileName));
    }
}
