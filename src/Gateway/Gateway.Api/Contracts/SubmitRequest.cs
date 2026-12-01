namespace Gateway.Api.Contracts;

public sealed record SubmitRequest(string StudentName, string AssignmentId, Guid ArtifactId);
