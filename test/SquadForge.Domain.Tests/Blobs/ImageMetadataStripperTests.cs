using System;
using System.Buffers.Binary;
using System.Linq;
using System.Text;
using Shouldly;
using Xunit;

namespace SquadForge.Blobs;

public class ImageMetadataStripperTests
{
    private readonly ImageMetadataStripper _stripper = new();

    [Fact]
    public void Jpeg_loses_exif_and_comments_but_keeps_the_image_segments()
    {
        byte[] jfif = [0xFF, 0xE0, 0x00, 0x04, 0x4A, 0x46];
        byte[] exif = [0xFF, 0xE1, 0x00, 0x06, .. "GPS!"u8];
        byte[] comment = [0xFF, 0xFE, 0x00, 0x04, 0x68, 0x69];
        byte[] quantization = [0xFF, 0xDB, 0x00, 0x03, 0x01];
        byte[] scan = [0xFF, 0xDA, 0x00, 0x02, 0x11, 0x22, 0xFF, 0xD9];
        byte[] jpeg = [0xFF, 0xD8, .. jfif, .. exif, .. comment, .. quantization, .. scan];

        var result = _stripper.Strip(jpeg, ImageFileInfo.Jpeg);

        result.ShouldBe([0xFF, 0xD8, .. jfif, .. quantization, .. scan]);
    }

    [Fact]
    public void Png_loses_text_and_exif_chunks()
    {
        byte[] signature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
        var header = PngChunk("IHDR", new byte[13]);
        var text = PngChunk("tEXt", "Comment\0secret"u8.ToArray());
        var exif = PngChunk("eXIf", "GPS!"u8.ToArray());
        var data = PngChunk("IDAT", [1, 2, 3]);
        var end = PngChunk("IEND", []);
        byte[] png = [.. signature, .. header, .. text, .. exif, .. data, .. end];

        var result = _stripper.Strip(png, ImageFileInfo.Png);

        result.ShouldBe([.. signature, .. header, .. data, .. end]);
    }

    [Fact]
    public void Webp_loses_exif_and_xmp_chunks_and_their_header_flags()
    {
        var extendedHeader = RiffChunk("VP8X", [0x08 | 0x04 | 0x10, 0, 0, 0, 0, 0, 0, 0, 0, 0]);
        var bitstream = RiffChunk("VP8L", [1, 2, 3]); // odd size, padded
        var exif = RiffChunk("EXIF", "GPS!"u8.ToArray());
        var xmp = RiffChunk("XMP ", "<x/>"u8.ToArray());
        var webp = Riff([.. extendedHeader, .. bitstream, .. exif, .. xmp]);

        var result = _stripper.Strip(webp, ImageFileInfo.Webp)!;

        var expectedHeader = RiffChunk("VP8X", [0x10, 0, 0, 0, 0, 0, 0, 0, 0, 0]);
        result.ShouldBe(Riff([.. expectedHeader, .. bitstream]));
    }

    [Fact]
    public void Truncated_files_are_rejected()
    {
        byte[] jpeg = [0xFF, 0xD8, 0xFF, 0xE1, 0x10, 0x00, 0x01];
        byte[] png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, .. PngChunk("IHDR", new byte[13]).Take(10)];

        _stripper.Strip(jpeg, ImageFileInfo.Jpeg).ShouldBeNull();
        _stripper.Strip(png, ImageFileInfo.Png).ShouldBeNull();
    }

    private static byte[] PngChunk(string type, byte[] data)
    {
        var length = new byte[4];
        BinaryPrimitives.WriteUInt32BigEndian(length, (uint)data.Length);
        return [.. length, .. Encoding.ASCII.GetBytes(type), .. data, 0, 0, 0, 0];
    }

    private static byte[] RiffChunk(string fourCc, byte[] data)
    {
        var size = new byte[4];
        BinaryPrimitives.WriteUInt32LittleEndian(size, (uint)data.Length);
        return data.Length % 2 == 1
            ? [.. Encoding.ASCII.GetBytes(fourCc), .. size, .. data, 0]
            : [.. Encoding.ASCII.GetBytes(fourCc), .. size, .. data];
    }

    private static byte[] Riff(byte[] chunks)
    {
        var size = new byte[4];
        BinaryPrimitives.WriteUInt32LittleEndian(size, (uint)(chunks.Length + 4));
        return [.. "RIFF"u8, .. size, .. "WEBP"u8, .. chunks];
    }
}
