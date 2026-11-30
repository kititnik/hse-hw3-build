namespace FileAnalysis.Api;

public sealed class AnalysisOptions
{
    public const string SectionName = "Analysis";

    public string[] SourceExtensions { get; init; } = [];
}
