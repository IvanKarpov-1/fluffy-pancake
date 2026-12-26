using FluffyPancake.API.Authorization;
using FluffyPancake.API.Extensions;
using FluffyPancake.Application.Features.Files;
using FluffyPancake.Application.Features.Files.DTOs;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FluffyPancake.API.Endpoints.Files;

public static class FileEndpoint
{
    /// <summary>Room for the multipart boundaries and headers around the file itself.</summary>
    private const long MultipartOverhead = 1024 * 1024;

    public static IEndpointRouteBuilder RegisterFileEndpoints(this IEndpointRouteBuilder app)
    {
        var files = app.MapGroup("api/files")
            .WithTags("Files")
            .RequireAuthorization(Policies.Admin)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden);

        // Uploads: one route per file type, because size limits are route metadata and each type
        // validates and answers differently. Adding a type = one more MapPost with its own limits.
        files.MapPost("/photos", UploadPhotos)
            .DisableAntiforgery() // JWT in a header, no cookies: nothing for antiforgery to protect.
            .WithMetadata(new RequestSizeLimitAttribute(PhotoValidator.MaxFileSize * PhotoValidator.MaxFiles + MultipartOverhead))
            .WithMetadata(new RequestFormLimitsAttribute { MultipartBodyLengthLimit = PhotoValidator.MaxFileSize })
            .ProducesProblem(StatusCodes.Status400BadRequest);

        // Everything else is type-agnostic: every file is a row in the Files table.
        files.MapDelete("/{id:guid}", Delete)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        return app;
    }

    private static async Task<Results<NoContent, ProblemHttpResult>> Delete(
        Guid id, IFileService service, CancellationToken ct)
        => (await service.DeleteAsync(id, ct)).ToHttp();

    private static async Task<Results<Ok<IReadOnlyList<FileResponse>>, ProblemHttpResult>> UploadPhotos(
        IFormFileCollection files, IPhotoService service, CancellationToken ct)
    {
        var streams = new List<Stream>(files.Count);

        try
        {
            var uploads = files.Select(file =>
            {
                var stream = file.OpenReadStream();
                streams.Add(stream);
                return new FileUpload(stream, file.FileName, file.Length);
            }).ToList();

            return (await service.UploadManyAsync(uploads, ct)).ToHttp();
        }
        finally
        {
            foreach (var stream in streams)
            {
                await stream.DisposeAsync();
            }
        }
    }
}