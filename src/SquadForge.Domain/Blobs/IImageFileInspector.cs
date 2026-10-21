using System;

namespace SquadForge.Blobs;

public interface IImageFileInspector
{
    /// <summary>
    /// Detects the real image type from the file signature (magic bytes) instead of trusting the client's
    /// content type or file name. Returns <c>null</c> for anything that is not a supported image.
    /// </summary>
    ImageFileInfo? Inspect(ReadOnlySpan<byte> content);
}
