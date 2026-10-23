namespace SquadForge.Blobs;

/// <summary>An uploaded image that passed the checks, without its embedded metadata.</summary>
public sealed record ProcessedImage(byte[] Content, ImageFileInfo Info);
