using System;
using System.Buffers.Binary;
using System.IO;
using System.Text;
using Volo.Abp.DependencyInjection;

namespace SquadForge.Blobs;

/// <summary>
/// Walks the container structure of each format and copies everything except metadata blocks; pixel data is
/// never decoded, so the image is byte-for-byte what was uploaded minus the metadata. The EXIF orientation flag
/// goes with the rest, so a phone photo is shown the way the camera stored it.
/// </summary>
public class ImageMetadataStripper : IImageMetadataStripper, ISingletonDependency
{
    private const byte JpegMarkerPrefix = 0xFF;
    private const byte JpegStartOfScan = 0xDA;
    private const byte JpegApp1 = 0xE1;   // EXIF and XMP
    private const byte JpegApp13 = 0xED;  // Photoshop resources (IPTC)
    private const byte JpegComment = 0xFE;

    private const int PngSignatureLength = 8;
    private static readonly string[] PngMetadataChunks = ["eXIf", "tEXt", "zTXt", "iTXt", "tIME"];

    private const int RiffHeaderLength = 12;
    private const byte WebpExifFlag = 0x08;
    private const byte WebpXmpFlag = 0x04;

    public byte[]? Strip(byte[] content, ImageFileInfo format)
    {
        try
        {
            if (format == ImageFileInfo.Jpeg)
            {
                return StripJpeg(content);
            }

            if (format == ImageFileInfo.Png)
            {
                return StripPng(content);
            }

            return format == ImageFileInfo.Webp ? StripWebp(content) : null;
        }
        catch (Exception ex) when (ex is ArgumentOutOfRangeException or IndexOutOfRangeException)
        {
            // A truncated file or a length field pointing past its end.
            return null;
        }
    }

    /// <summary>Segments up to the start of scan: 0xFF, marker, 2-byte big-endian length (including itself).</summary>
    private static byte[]? StripJpeg(byte[] content)
    {
        using var output = new MemoryStream(content.Length);
        output.Write(content, 0, 2); // SOI
        var position = 2;

        while (position < content.Length)
        {
            if (content[position] != JpegMarkerPrefix)
            {
                return null;
            }

            var marker = content[position + 1];
            if (marker == JpegMarkerPrefix)
            {
                position++; // fill byte
                continue;
            }

            if (marker == JpegStartOfScan)
            {
                // Entropy-coded image data follows; no metadata after this point.
                output.Write(content, position, content.Length - position);
                return output.ToArray();
            }

            var length = BinaryPrimitives.ReadUInt16BigEndian(content.AsSpan(position + 2, 2));
            var segmentLength = 2 + length;
            if (length < 2 || position + segmentLength > content.Length)
            {
                return null;
            }

            if (marker is not (JpegApp1 or JpegApp13 or JpegComment))
            {
                output.Write(content, position, segmentLength);
            }

            position += segmentLength;
        }

        return null;
    }

    /// <summary>Chunks after the signature: 4-byte big-endian data length, type, data, CRC.</summary>
    private static byte[]? StripPng(byte[] content)
    {
        using var output = new MemoryStream(content.Length);
        output.Write(content, 0, PngSignatureLength);
        var position = PngSignatureLength;

        while (position + 8 <= content.Length)
        {
            var dataLength = BinaryPrimitives.ReadUInt32BigEndian(content.AsSpan(position, 4));
            var type = Encoding.ASCII.GetString(content, position + 4, 4);
            var chunkLength = 12L + dataLength;
            if (position + chunkLength > content.Length)
            {
                return null;
            }

            if (Array.IndexOf(PngMetadataChunks, type) < 0)
            {
                output.Write(content, position, (int)chunkLength);
            }

            position += (int)chunkLength;
            if (type == "IEND")
            {
                return output.ToArray();
            }
        }

        return null;
    }

    /// <summary>
    /// RIFF chunks after the "RIFF size WEBP" header: FourCC, 4-byte little-endian size, data padded to an even
    /// length. The extended-format header (VP8X) announces EXIF/XMP with flags, which are cleared with the chunks.
    /// </summary>
    private static byte[]? StripWebp(byte[] content)
    {
        using var output = new MemoryStream(content.Length);
        output.Write(content, 0, RiffHeaderLength);
        var position = RiffHeaderLength;

        while (position + 8 <= content.Length)
        {
            var fourCc = Encoding.ASCII.GetString(content, position, 4);
            var size = BinaryPrimitives.ReadUInt32LittleEndian(content.AsSpan(position + 4, 4));
            var chunkLength = 8L + size + (size & 1);
            if (position + 8 + size > content.Length)
            {
                return null;
            }

            chunkLength = Math.Min(chunkLength, content.Length - position);
            if (fourCc is not ("EXIF" or "XMP "))
            {
                var chunk = content.AsSpan(position, (int)chunkLength).ToArray();
                if (fourCc == "VP8X" && size > 0)
                {
                    chunk[8] &= unchecked((byte)~(WebpExifFlag | WebpXmpFlag));
                }

                output.Write(chunk);
            }

            position += (int)chunkLength;
        }

        var result = output.ToArray();
        BinaryPrimitives.WriteUInt32LittleEndian(result.AsSpan(4, 4), (uint)(result.Length - 8));
        return result;
    }
}
