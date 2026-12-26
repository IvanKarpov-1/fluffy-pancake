using FluffyPancake.Application.Abstractions;
using FluffyPancake.Application.Abstractions.Files;
using FluffyPancake.Application.Abstractions.Posts;
using FluffyPancake.Application.Features.Posts.DTOs;
using FluffyPancake.Domain.Common;

namespace FluffyPancake.Application.Features.Posts.PostPhotograph;

public sealed class PostPhotographService(
    IPostRepository posts,
    IUnitOfWork unitOfWork,
    TimeProvider time,
    IFileStorage storage,
    IFileRepository files
) : PostService<Domain.Entities.Posts.PostPhotograph, PostPhotographRequest>(posts, unitOfWork, time, storage)
{
    protected override Domain.Entities.Posts.PostPhotograph Instantiate(PostPhotographRequest request) =>
        new() { Title = request.Title };

    protected override async Task<Result> ApplyAsync(
        Domain.Entities.Posts.PostPhotograph post, PostPhotographRequest request, CancellationToken ct)
    {
        var image = await files.GetPhotoByIdAsync(request.ImageId, ct);
        if (image is null) return (Errors)PostErrors.ImageNotFound;

        post.Image = image;
        post.ImageId = image.Id;
        post.TakenAt = request.TakenAt;
        post.Location = string.IsNullOrWhiteSpace(request.Location) ? null : request.Location.Trim();
        return Result.Ok();
    }
}