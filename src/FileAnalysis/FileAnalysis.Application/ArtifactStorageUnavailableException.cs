namespace FileAnalysis.Application;

public sealed class ArtifactStorageUnavailableException : Exception
{
    public ArtifactStorageUnavailableException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
