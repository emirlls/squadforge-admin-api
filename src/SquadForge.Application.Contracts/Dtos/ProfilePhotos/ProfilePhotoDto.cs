namespace SquadForge.Dtos.ProfilePhotos;

/// <param name="IsEnabled">Whether an administrator has switched profile photos on.</param>
/// <param name="PhotoUrl">The current user's photo; <c>null</c> without a photo or while the feature is off.</param>
public record ProfilePhotoDto(bool IsEnabled, string? PhotoUrl);
