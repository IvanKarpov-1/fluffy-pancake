using System.Diagnostics;
using FluffyPancake.Domain.Common;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FluffyPancake.API.Extensions;

public static class ResultToHttp
{
    public static Results<Ok<T>, ProblemHttpResult> ToHttp<T>(this Result<T> result) => result switch
    {
        T value => TypedResults.Ok(value),
        Errors errors => errors.ToProblem(),
        _ => throw new UnreachableException("Result has no value."),
    };

    public static Results<NoContent, ProblemHttpResult> ToHttp(this Result result) => result switch
    {
        Success => TypedResults.NoContent(),
        Errors errors => errors.ToProblem(),
        _ => throw new UnreachableException("Result has no value."),
    };

    public static ProblemHttpResult ToProblem(this Errors errors) => TypedResults.Problem(
        statusCode: errors.First.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError,
        },
        title: errors.First.Code,
        detail: errors.First.Description,
        extensions: new Dictionary<string, object?> { ["errors"] = errors.Items });
}