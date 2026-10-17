using System.IO;

namespace SquadForge.Models.Teams;

public sealed record TeamLogoFile(Stream Content, string FileName, string ContentType);
