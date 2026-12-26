using FluffyPancake.Application.Abstractions;
using FluffyPancake.Application.Abstractions.Files;
using FluffyPancake.Application.Abstractions.Posts;
using FluffyPancake.Application.Features.Posts.DTOs;
using FluffyPancake.Domain.Common;

namespace FluffyPancake.Application.Features.Posts.PostWriting;

public sealed class PostWritingService(
    IPostRepository posts,
    IUnitOfWork unitOfWork,
    TimeProvider time,
    IFileStorage storage
) : PostService<Domain.Entities.Posts.PostWriting, PostWritingRequest>(posts, unitOfWork, time, storage)
{
    private const int WordsPerMinute = 200;

    protected override Domain.Entities.Posts.PostWriting Instantiate(PostWritingRequest request) =>
        new() { Title = request.Title, Content = request.Content };

    protected override Result Validate(PostWritingRequest request) =>
        string.IsNullOrWhiteSpace(request.Content) ? (Errors)PostErrors.ContentRequired : Result.Ok();

    protected override Task<Result> ApplyAsync(Domain.Entities.Posts.PostWriting post, PostWritingRequest request, CancellationToken ct)
    {
        post.Content = request.Content;
        post.ReadingTimeMinutes = EstimateReadingTime(request.Content);
        return Task.FromResult(Result.Ok());
    }

    private static int EstimateReadingTime(string content)
    {
        var words = content.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;
        return Math.Max(1, (int)Math.Ceiling(words / (double)WordsPerMinute));
    }
}