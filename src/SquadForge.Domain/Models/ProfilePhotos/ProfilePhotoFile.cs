using System.IO;

namespace SquadForge.Models.ProfilePhotos;

public sealed record ProfilePhotoFile(Stream Content, string FileName, string ContentType);
