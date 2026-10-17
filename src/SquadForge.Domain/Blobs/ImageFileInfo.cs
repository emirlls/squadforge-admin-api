using System;
using System.Collections.Generic;
using System.Linq;

namespace SquadForge.Blobs;

public sealed record ImageFileInfo(string Extension, string ContentType)
{
    public static readonly ImageFileInfo Png = new(".png", "image/png");
    public static readonly ImageFileInfo Jpeg = new(".jpg", "image/jpeg");
    public static readonly ImageFileInfo Webp = new(".webp", "image/webp");

    public static IReadOnlyList<ImageFileInfo> Supported { get; } = [Png, Jpeg, Webp];

    public static ImageFileInfo? FromFileName(string fileName)
    {
        return Supported.FirstOrDefault(image => fileName.EndsWith(image.Extension, StringComparison.OrdinalIgnoreCase));
    }
}
