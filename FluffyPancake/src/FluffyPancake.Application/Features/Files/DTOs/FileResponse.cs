namespace FluffyPancake.Application.Features.Files.DTOs;

/// <param name="Size">The uploaded original's size in bytes.</param>
/// <param name="TakenAt">
/// EXIF capture time: the camera's wall clock, no time zone (serialized without an offset). Null if the photo has none.
/// The editor uses it to pre-fill "date taken".
/// </param>
public sealed record FileResponse(Guid Id, string Url, string Name, long Size, DateTime? TakenAt);
