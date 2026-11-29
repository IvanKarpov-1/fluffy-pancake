namespace FluffyPancake.Domain.Common;

public enum ErrorType
{
    Failure,
    Validation,
    NotFound,
    Conflict,
    Unauthorized
}

public sealed record Error(string Code, string Description, ErrorType Type = ErrorType.Failure)
{
    public static Error Failure(string code, string description) => new(code, description);
    public static Error NotFound(string code, string description) => new(code, description, ErrorType.NotFound);
    public static Error Validation(string code, string description) => new(code, description, ErrorType.Validation);
    public static Error Conflict(string code, string description) => new(code, description, ErrorType.Conflict);
}

public sealed record Errors
{
    public IReadOnlyList<Error> Items { get; }
    public Error First => Items[0];

    private Errors(IReadOnlyList<Error> items) => Items = items;

    public static Errors Of(Error first, params IEnumerable<Error> rest) => new([first, .. rest]);

    public static implicit operator Errors(Error error) => new([error]);
}

public readonly record struct Success;

public union Result<T>(T, Errors);

public union Result(Success, Errors)
{
    public static Result Ok() => new Success();
}