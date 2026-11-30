namespace FileAnalysis.Api;

public sealed record SubmitRequest(string StudentName, string AssignmentId, Guid ArtifactId);
