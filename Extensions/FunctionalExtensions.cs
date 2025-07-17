namespace BankAccountES.Extensions;

public static class FunctionalExtensions
{
    public static Option<T> ToOption<T>(this T? value) where T : notnull
        => value == null ? None : Some(value);

    public static Task<Option<T>> MapToOption<T>(this Task<T?> task) where T : class
        => task.Map(value => value.ToOption());

    public static Validation<T> ToValidation<T>(this Option<T> opt, Error error)
        => opt.Match(
            () => Invalid(error),
            value => Valid(value)
        );

    public static Task<Validation<T>> MapToValidation<T>(this Task<Option<T>> task, Error error)
        => task.Map(opt => opt.ToValidation(error));

    public static IResult ToAPIResult<T>(this Validation<T> validation)
        => validation.Match(
            Invalid: errors => Results.BadRequest(new { errors = errors.Select(e => e.Message) }),
            Valid: value => Results.Ok(value)
        );

    public static Task<IResult> ToAPIResult<T>(this Task<Validation<T>> result)
        => result.Map(
            Faulted: OnFaulted,
            Completed: val => val.ToAPIResult()
        );

    private static IResult OnFaulted(Exception ex)
    {
        Console.WriteLine($"Exception: {ex.Message}");
        return
            Results.Problem(
                detail: $"Unexpected internal server error! Message: {ex.Message}",
                statusCode: 500
            );
    }
}