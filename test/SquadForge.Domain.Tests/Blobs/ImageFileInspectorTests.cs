using System.Text;
using Shouldly;
using SquadForge.Blobs;
using Xunit;

namespace SquadForge.Blobs;

public class ImageFileInspectorTests
{
    private readonly ImageFileInspector _inspector = new();

    [Fact]
    public void Detects_png_jpeg_and_webp_from_their_signature()
    {
        _inspector.Inspect([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00]).ShouldBe(ImageFileInfo.Png);
        _inspector.Inspect([0xFF, 0xD8, 0xFF, 0xE0, 0x00]).ShouldBe(ImageFileInfo.Jpeg);
        _inspector.Inspect(Encoding.ASCII.GetBytes("RIFF\u0010\0\0\0WEBPVP8 ")).ShouldBe(ImageFileInfo.Webp);
    }

    [Fact]
    public void Rejects_anything_else_even_with_an_image_name()
    {
        _inspector.Inspect(Encoding.UTF8.GetBytes("<svg onload=alert(1)>")).ShouldBeNull();
        _inspector.Inspect([]).ShouldBeNull();
    }
}
