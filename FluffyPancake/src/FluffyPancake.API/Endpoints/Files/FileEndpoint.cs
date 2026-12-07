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
        var files = app.MapGroup("api/files").WithTags("Files");

        files.MapPost("/", Upload)
            .RequireAuthorization(Policies.Admin)
            .DisableAntiforgery() // JWT in a header, no cookies: nothing for antiforgery to protect.
            // Kestrel's default body limit (~28.6 MB) is below FileValidator.MaxFileSize, so raise it for this route only.
            .WithMetadata(new RequestSizeLimitAttribute(FileValidator.MaxFileSize + MultipartOverhead))
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden);

        return app;
    }

    private static async Task<Results<Ok<FileResponse>, ProblemHttpResult>> Upload(
        IFormFile file, IFileService service, CancellationToken ct)
    {
        await using var stream = file.OpenReadStream();
        var upload = new FileUpload(stream, file.FileName, file.Length);
        return (await service.UploadAsync(upload, ct)).ToHttp();
    }
}
