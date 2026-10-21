using System;
using Volo.Abp.DependencyInjection;

namespace SquadForge.Blobs;

public class ImageFileInspector : IImageFileInspector, ISingletonDependency
{
    private static readonly byte[] PngSignature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
    private static readonly byte[] JpegSignature = [0xFF, 0xD8, 0xFF];
    private static readonly byte[] RiffSignature = "RIFF"u8.ToArray();
    private static readonly byte[] WebpSignature = "WEBP"u8.ToArray();

    public ImageFileInfo? Inspect(ReadOnlySpan<byte> content)
    {
        if (content.StartsWith(PngSignature))
        {
            return ImageFileInfo.Png;
        }

        if (content.StartsWith(JpegSignature))
        {
            return ImageFileInfo.Jpeg;
        }

        // RIFF....WEBP: bytes 4-7 hold the chunk size.
        if (content.Length >= 12 && content.StartsWith(RiffSignature) && content.Slice(8, 4).SequenceEqual(WebpSignature))
        {
            return ImageFileInfo.Webp;
        }

        return null;
    }
}
