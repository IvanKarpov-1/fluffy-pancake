using System.Globalization;
using FluffyPancake.Application.Abstractions.Files;
using Microsoft.Extensions.Options;

namespace FluffyPancake.Infrastructure.Files;

/// <summary>Stores files under <see cref="FileStorageOptions.RootPath"/> in <c>yyyy/MM</c> folders (UTC).</summary>
public sealed class LocalFileStorage(IOptions<FileStorageOptions> options, TimeProvider time) : IFileStorage
{
    private readonly string _root = Path.GetFullPath(options.Value.RootPath);

    public async Task<string> SaveAsync(Stream stream, string fileName, string extension,
        CancellationToken ct = default)
    {
        var directory = time.GetUtcNow().ToString("yyyy/MM", CultureInfo.InvariantCulture);
        var relativePath = $"{directory}/{fileName}{extension}";
        var fullPath = Resolve(relativePath);

        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

        // CreateNew: never overwrite an existing file (names are GUIDs, so a clash means a bug).
        await using var fileStream = new FileStream(
            fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, bufferSize: 81920, useAsync: true);
        await stream.CopyToAsync(fileStream, ct);

        return relativePath;
    }

    public Stream? OpenRead(string path)
    {
        var fullPath = Resolve(path);
        return !File.Exists(fullPath)
            ? null
            : new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize: 81920,
                useAsync: true);
    }

    public Task DeleteAsync(string path, CancellationToken ct = default)
    {
        var fullPath = Resolve(path);
        if (File.Exists(fullPath)) File.Delete(fullPath);
        return Task.CompletedTask;
    }

    public string GetPublicUrl(string path) => $"{options.Value.PublicBaseUrl.TrimEnd('/')}/{path.TrimStart('/')}";

    /// <summary>Turns a relative path into a full one and refuses anything that escapes the root (e.g. "../../etc/passwd").</summary>
    private string Resolve(string relativePath)
    {
        var fullPath = Path.GetFullPath(Path.Combine(_root, relativePath));
        var rootWithSeparator =
            _root.EndsWith(Path.DirectorySeparatorChar) ? _root : _root + Path.DirectorySeparatorChar;

        return !fullPath.StartsWith(rootWithSeparator, StringComparison.Ordinal)
            ? throw new InvalidOperationException($"Path '{relativePath}' is outside the file storage root.")
            : fullPath;
    }
}