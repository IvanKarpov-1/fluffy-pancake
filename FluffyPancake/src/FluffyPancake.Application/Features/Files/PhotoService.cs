using FluffyPancake.Application.Abstractions;
using FluffyPancake.Application.Abstractions.Files;
using FluffyPancake.Application.Features.Files.DTOs;
using FluffyPancake.Domain.Common;
using FluffyPancake.Domain.Entities.Files;

namespace FluffyPancake.Application.Features.Files;

/// <summary>
/// Stores each photo in a folder of its own: the original (private, untouched, with its metadata)
/// and WebP versions for the site (public, metadata removed), e.g.
/// <c>2026/12/{id}/original.jpg</c>, <c>2026/12/{id}/thumbnail.webp</c>, <c>2026/12/{id}/display.webp</c>.
/// </summary>
public sealed class PhotoService(
    IUnitOfWork unitOfWork,
    IFileStorage fileStorage,
    IFileRepository fileRepository,
    IPhotoProcessor photoProcessor,
    TimeProvider time
) : IPhotoService
{
    private const int NameMaxLength = 255;
    private const string VariantExtension = ".webp";
    private const string VariantContentType = "image/webp";

    public async Task<Result<IReadOnlyList<FileResponse>>> UploadManyAsync(IReadOnlyList<FileUpload> files,
        CancellationToken ct = default)
    {
        if (files.Count == 0) return (Errors)FileErrors.NoFiles;
        if (files.Count > PhotoValidator.MaxFiles) return (Errors)FileErrors.TooMany;

        var checkedFiles = new List<(FileUpload File, DetectedFileType Type, PhotoInfo Info)>(files.Count);
        foreach (var file in files)
        {
            var validation = await PhotoValidator.ValidateAsync(file, ct);
            if (validation is Errors errors) return errors;

            var info = await photoProcessor.IdentifyAsync(file.FileStream, ct);
            file.FileStream.Position = 0;
            if (info is null) return (Errors)FileErrors.Unreadable;
            if ((long)info.Width * info.Height > PhotoValidator.MaxPixels) return (Errors)FileErrors.TooManyPixels;

            checkedFiles.Add((file, (DetectedFileType)validation.Value!, info));
        }

        var saved = new List<(string Path, FileVisibility Visibility)>();
        try
        {
            var responses = new List<FileResponse>(checkedFiles.Count);
            foreach (var (file, type, info) in checkedFiles)
            {
                var photoId = Guid.NewGuid();

                var originalPath = await fileStorage.SaveAsync(
                    file.FileStream, $"{photoId}/original", type.Extension, FileVisibility.Private, ct);
                saved.Add((originalPath, FileVisibility.Private));
                file.FileStream.Position = 0;

                var photo = new Photo
                {
                    Id = photoId,
                    Path = originalPath,
                    Name = DisplayName(file.FileName, $"{photoId}{type.Extension}"),
                    Extension = type.Extension,
                    ContentType = type.ContentType,
                    Size = file.Size,
                    Width = info.Width,
                    Height = info.Height,
                    TakenAt = info.TakenAt,
                    CreatedAt = time.GetUtcNow().UtcDateTime,
                };

                var variants = await photoProcessor.CreateVariantsAsync(file.FileStream, PhotoVariants.All, ct);
                try
                {
                    foreach (var variant in variants)
                    {
                        var kind = variant.Spec.Kind.ToString().ToLowerInvariant();
                        var variantPath = await fileStorage.SaveAsync(
                            variant.Content, $"{photoId}/{kind}", VariantExtension, FileVisibility.Public, ct);
                        saved.Add((variantPath, FileVisibility.Public));

                        photo.Variants.Add(new PhotoVariant
                        {
                            Kind = variant.Spec.Kind,
                            Path = variantPath,
                            ContentType = VariantContentType,
                            Width = variant.Width,
                            Height = variant.Height,
                            Size = variant.Content.Length,
                        });
                    }
                }
                finally
                {
                    foreach (var variant in variants) await variant.Content.DisposeAsync();
                }

                fileRepository.Add(photo);

                var display = photo.Variants.First(v => v.Kind == PhotoVariantKind.Display);
                responses.Add(new FileResponse(
                    photo.Id, fileStorage.GetPublicUrl(display.Path), photo.Name, photo.Size, photo.TakenAt));
            }

            await unitOfWork.SaveChangesAsync(ct);
            return responses;
        }
        catch
        {
            foreach (var (path, visibility) in saved)
                await fileStorage.DeleteAsync(path, visibility, CancellationToken.None);
            throw;
        }
    }

    /// <summary>The client's file name, used for display only. Never part of the stored path.</summary>
    private static string DisplayName(string clientFileName, string fallback)
    {
        var name = Path.GetFileName(clientFileName).Trim();
        if (string.IsNullOrEmpty(name)) return fallback;
        return name.Length <= NameMaxLength ? name : name[..NameMaxLength];
    }
}
