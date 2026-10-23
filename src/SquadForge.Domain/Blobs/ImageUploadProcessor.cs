using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.DependencyInjection;

namespace SquadForge.Blobs;

/// <summary>
/// Reads an uploaded image within its size limit, checks the real file type from its signature and strips the
/// embedded metadata (camera, GPS) before anything is stored.
/// </summary>
public class ImageUploadProcessor : ITransientDependency
{
    private const int ReadBufferSize = 81920;

    private readonly IImageFileInspector _imageFileInspector;
    private readonly IImageMetadataStripper _metadataStripper;

    public ImageUploadProcessor(IImageFileInspector imageFileInspector, IImageMetadataStripper metadataStripper)
    {
        _imageFileInspector = imageFileInspector;
        _metadataStripper = metadataStripper;
    }

    public async Task<ProcessedImage> ProcessAsync(
        Stream content,
        ImageUploadRules rules,
        CancellationToken cancellationToken = default
    )
    {
        var bytes = await ReadWithLimitAsync(content, rules, cancellationToken);
        if (bytes.Length == 0)
        {
            throw new BusinessException(rules.EmptyCode);
        }

        var image = _imageFileInspector.Inspect(bytes)
                    ?? throw new BusinessException(rules.UnsupportedFormatCode);
        bytes = _metadataStripper.Strip(bytes, image)
                ?? throw new BusinessException(rules.UnsupportedFormatCode);

        return new ProcessedImage(bytes, image);
    }

    private static async Task<byte[]> ReadWithLimitAsync(Stream content, ImageUploadRules rules, CancellationToken cancellationToken)
    {
        using var buffer = new MemoryStream();
        var chunk = new byte[ReadBufferSize];
        int read;

        while ((read = await content.ReadAsync(chunk, cancellationToken)) > 0)
        {
            if (buffer.Length + read > rules.MaxSizeInBytes)
            {
                throw new BusinessException(rules.TooLargeCode)
                    .WithData("MaxSizeInMegabytes", rules.MaxSizeInMegabytes);
            }

            buffer.Write(chunk, 0, read);
        }

        return buffer.ToArray();
    }
}
