using FileStoring.Domain.Artifacts;

namespace FileStoring.Application;

public sealed record ArtifactContent(Artifact Artifact, Stream Content);
