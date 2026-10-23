namespace SquadForge.Blobs;

/// <summary>Size limit of an uploaded image and the error codes its feature reports.</summary>
public sealed record ImageUploadRules(
    int MaxSizeInMegabytes,
    string EmptyCode,
    string TooLargeCode,
    string UnsupportedFormatCode
)
{
    public long MaxSizeInBytes => MaxSizeInMegabytes * 1024L * 1024L;
}
