using System.Globalization;
using FluffyPancake.Application.Abstractions.Files;
using Microsoft.Extensions.Options;

namespace FluffyPancake.Infrastructure.Files;

/// <summary>
/// Stores files on disk in <c>yyyy/MM</c> folders (UTC). Public files go under
/// <see cref="FileStorageOptions.PublicRootPath"/> (served as static files), private ones under
/// <see cref="FileStorageOptions.PrivateRootPath"/> (never served).
/// </summary>
public sealed class LocalFileStorage(IOptions<FileStorageOptions> options, TimeProvider time) : IFileStorage
{
    private readonly string _publicRoot = Path.GetFullPath(options.Value.PublicRootPath);
    private readonly string _privateRoot = Path.GetFullPath(options.Value.PrivateRootPath);

    public async Task<string> SaveAsync(Stream stream, string fileName, string extension, FileVisibility visibility,
        CancellationToken ct = default)
    {
        var directory = time.GetUtcNow().ToString("yyyy/MM", CultureInfo.InvariantCulture);
        var relativePath = $"{directory}/{fileName}{extension}";
        var fullPath = Resolve(relativePath, visibility);

        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

        // CreateNew: never overwrite an existing file (names are GUIDs, so a clash means a bug).
        await using var fileStream = new FileStream(
            fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, bufferSize: 81920, useAsync: true);
        await stream.CopyToAsync(fileStream, ct);

        return relativePath;
    }

    public Stream? OpenRead(string path, FileVisibility visibility)
    {
        var fullPath = Resolve(path, visibility);
        return !File.Exists(fullPath)
            ? null
            : new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize: 81920,
                useAsync: true);
    }

    public Task DeleteAsync(string path, FileVisibility visibility, CancellationToken ct = default)
    {
        var fullPath = Resolve(path, visibility);
        if (File.Exists(fullPath)) File.Delete(fullPath);

        // Photos live in a folder of their own: remove it once its last file is gone.
        var directory = Path.GetDirectoryName(fullPath);
        if (directory is not null && Directory.Exists(directory) && !Directory.EnumerateFileSystemEntries(directory).Any())
            Directory.Delete(directory);

        return Task.CompletedTask;
    }

    public string GetPublicUrl(string path) => $"{options.Value.PublicBaseUrl.TrimEnd('/')}/{path.TrimStart('/')}";

    /// <summary>Turns a relative path into a full one and refuses anything that escapes the root (e.g. "../../etc/passwd").</summary>
    private string Resolve(string relativePath, FileVisibility visibility)
    {
        var root = visibility == FileVisibility.Public ? _publicRoot : _privateRoot;
        var fullPath = Path.GetFullPath(Path.Combine(root, relativePath));
        var rootWithSeparator = root.EndsWith(Path.DirectorySeparatorChar) ? root : root + Path.DirectorySeparatorChar;

        return !fullPath.StartsWith(rootWithSeparator, StringComparison.Ordinal)
            ? throw new InvalidOperationException($"Path '{relativePath}' is outside the file storage root.")
            : fullPath;
    }
}
