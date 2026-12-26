using FluffyPancake.Application.Abstractions;
using FluffyPancake.Application.Abstractions.Files;
using FluffyPancake.Application.Abstractions.Posts;
using FluffyPancake.Application.Features.Posts.DTOs;
using FluffyPancake.Domain.Common;
using FluffyPancake.Domain.Entities.Posts;

namespace FluffyPancake.Application.Features.Posts;

/// <summary>
/// Template-method base for kind-specific post services.
/// The public workflows (create / update / delete) are NOT virtual: they always run the shared steps,
/// and call the protected hooks below for the parts that differ per kind.
/// </summary>
public abstract class PostService<TPost, TRequest>(
    IPostRepository posts,
    IUnitOfWork unitOfWork,
    TimeProvider time,
    IFileStorage storage
)
    where TPost : PostBase
    where TRequest : PostRequest
{
    // ---- Workflows ---------------------------------------------------------------------------

    public async Task<Result<PostResponse>> CreateAsync(TRequest request, CancellationToken ct = default)
    {
        if (ValidateShared(request) is Errors sharedErrors) return sharedErrors;
        if (Validate(request) is Errors kindErrors) return kindErrors;

        var post = Instantiate(request);
        ApplyShared(post, request);
        if (await ApplyAsync(post, request, ct) is Errors applyErrors) return applyErrors;

        post.CreatedAt = Now;
        posts.Add(post);
        await unitOfWork.SaveChangesAsync(ct);

        return post.ToResponse(storage);
    }

    public async Task<Result<PostResponse>> UpdateAsync(int number, TRequest request, CancellationToken ct = default)
    {
        if (ValidateShared(request) is Errors sharedErrors) return sharedErrors;
        if (Validate(request) is Errors kindErrors) return kindErrors;

        var post = await posts.GetByNumberAsync<TPost>(number, ct);
        if (post is null) return (Errors)PostErrors.NotFound;

        ApplyShared(post, request);
        if (await ApplyAsync(post, request, ct) is Errors applyErrors) return applyErrors;

        post.UpdatedAt = Now;
        await unitOfWork.SaveChangesAsync(ct);

        return post.ToResponse(storage);
    }

    public async Task<Result> DeleteAsync(int number, CancellationToken ct = default)
    {
        var post = await posts.GetByNumberAsync<TPost>(number, ct);
        if (post is null) return (Errors)PostErrors.NotFound;

        post.IsDeleted = true;
        post.DeletedAt = Now;
        await unitOfWork.SaveChangesAsync(ct);

        return Result.Ok();
    }

    // ---- Hooks for subclasses ----------------------------------------------------------------

    /// <summary>Create a new entity. Only set what the compiler forces (required members); the rest goes in <see cref="ApplyAsync"/>.</summary>
    protected abstract TPost Instantiate(TRequest request);

    /// <summary>Copy kind-specific fields from the request onto the entity. Runs on both create and update.</summary>
    protected abstract Task<Result> ApplyAsync(TPost post, TRequest request, CancellationToken ct);

    /// <summary>Kind-specific validation that needs no I/O. Runs after the shared validation.</summary>
    protected virtual Result Validate(TRequest request) => Result.Ok();

    // ---- Shared steps ------------------------------------------------------------------------

    protected DateTime Now => time.GetUtcNow().UtcDateTime;

    private static Result ValidateShared(TRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title)) return (Errors)PostErrors.TitleRequired;
        if (request.Title.Length > PostErrors.TitleMaxLength) return (Errors)PostErrors.TitleTooLong;
        return Result.Ok();
    }

    private static void ApplyShared(TPost post, TRequest request)
    {
        post.Title = request.Title.Trim();
        post.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
    }
}