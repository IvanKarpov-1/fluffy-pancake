using FluffyPancake.API.Extensions;
using FluffyPancake.Application.Features.Posts;
using FluffyPancake.Application.Features.Posts.DTOs;
using FluffyPancake.Application.Features.Posts.PostPhotograph;
using FluffyPancake.Application.Features.Posts.PostWriting;
using FluffyPancake.Domain.Common;
using FluffyPancake.Domain.Common.Enums;
using FluffyPancake.Domain.Entities.Posts;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FluffyPancake.API.Endpoints.Posts;

public static class PostEndpoints
{
    public const string AdminPolicy = "posts-admin";

    public static IEndpointRouteBuilder RegisterPostEndpoints(this IEndpointRouteBuilder app)
    {
        var posts = app.MapGroup("api/posts").WithTags("Posts");

        // Reads: kind-agnostic, public.
        posts.MapGet("/", GetFeed)
            .AllowAnonymous()
            .ProducesProblem(StatusCodes.Status400BadRequest);

        posts.MapGet("/{number:int}", GetByNumber)
            .AllowAnonymous()
            .ProducesProblem(StatusCodes.Status404NotFound);

        // Writes: one group per kind, admin only. Adding a kind = one more line here.
        var admin = posts.MapGroup("").RequireAuthorization(AdminPolicy);
        admin.MapKind<PostWritingService, PostWriting, PostWritingRequest>("writings");
        admin.MapKind<PostPhotographService, PostPhotograph, PostPhotographRequest>("photographs");

        return app;
    }

    /// <summary>Maps POST /{segment}, PUT /{segment}/{number}, DELETE /{segment}/{number} for one post kind.</summary>
    private static void MapKind<TService, TPost, TRequest>(this RouteGroupBuilder group, string segment)
        where TService : PostService<TPost, TRequest>
        where TPost : PostBase
        where TRequest : PostRequest
    {
        var kind = group.MapGroup(segment);

        // ASP0034: the validation source generator can't see through the generic TRequest/TService,
        // so it skips them. Intended: requests carry no validation attributes; PostService validates
        // every request (ValidateShared + Validate) before anything is written.
#pragma warning disable ASP0034
        kind.MapPost("/", async Task<Results<Ok<PostResponse>, ProblemHttpResult>> (
                    TRequest request, TService service, CancellationToken ct)
                => (await service.CreateAsync(request, ct)).ToHttp())
            .ProducesProblem(StatusCodes.Status400BadRequest);

        kind.MapPut("/{number:int}", async Task<Results<Ok<PostResponse>, ProblemHttpResult>> (
                    int number, TRequest request, TService service, CancellationToken ct)
                => (await service.UpdateAsync(number, request, ct)).ToHttp())
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);

        kind.MapDelete("/{number:int}", async Task<Results<NoContent, ProblemHttpResult>> (
                    int number, TService service, CancellationToken ct)
                => (await service.DeleteAsync(number, ct)).ToHttp())
            .ProducesProblem(StatusCodes.Status404NotFound);
#pragma warning restore ASP0034
    }

    private static async Task<Results<Ok<IReadOnlyList<PostResponse>>, ProblemHttpResult>> GetFeed(
        IPostFeedService feed, CancellationToken ct, string? kind = null, int skip = 0, int take = 20)
    {
        PostKind? parsedKind = null;

        if (kind is null) return (await feed.GetFeedAsync(parsedKind, skip, take, ct)).ToHttp();
        if (!Enum.TryParse<PostKind>(kind, ignoreCase: true, out var k) || !Enum.IsDefined(k))
            return ((Errors)Error.Validation("Posts.InvalidKind", $"Unknown post kind '{kind}'.")).ToProblem();
        parsedKind = k;

        return (await feed.GetFeedAsync(parsedKind, skip, take, ct)).ToHttp();
    }

    private static async Task<Results<Ok<PostResponse>, ProblemHttpResult>> GetByNumber(
        int number, IPostFeedService feed, CancellationToken ct)
        => (await feed.GetByNumberAsync(number, ct)).ToHttp();
}