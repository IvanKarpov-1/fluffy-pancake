namespace FluffyPancake.Application.Abstractions.Files;

/// <summary>
/// Where file bytes live. Paths are relative to the storage root, always with '/' separators
/// (e.g. <c>2026/12/3f2a….jpg</c>): that is what goes in the database.
/// </summary>
public interface IFileStorage
{
    /// <summary>Saves the stream as <c>{fileName}{extension}</c> (<paramref name="extension"/> includes the dot). Returns the relative path.</summary>
    Task<string> SaveAsync(Stream stream, string fileName, string extension, CancellationToken ct = default);

    /// <summary>Opens a stored file for reading, or null if it does not exist. The caller disposes the stream.</summary>
    Stream? OpenRead(string path);

    Task DeleteAsync(string path, CancellationToken ct = default);

    /// <summary>The URL a browser can load the file from.</summary>
    string GetPublicUrl(string path);
}
