namespace SquadForge.Blobs;

/// <summary>
/// Removes embedded metadata (EXIF with camera and GPS data, XMP, text comments) from an uploaded image without
/// re-encoding it. A logo photographed with a phone would otherwise publish where it was taken.
/// </summary>
public interface IImageMetadataStripper
{
    /// <returns>The image without metadata, or <c>null</c> when the file is not a well-formed image of that format.</returns>
    byte[]? Strip(byte[] content, ImageFileInfo format);
}
