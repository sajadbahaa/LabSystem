
namespace LAB.ApiClient.Helper;

public sealed class ApiResult<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public ApiError? Error { get; }
    private ApiResult(bool ok, T? value, ApiError? err) { IsSuccess = ok; Value = value; Error = err; }
    public static ApiResult<T> Success(T value) => new(true, value, null);
    public static ApiResult<T> Fail(string message, int? statusCode = null, string? details = null)
        => new(false, default, new ApiError(message, statusCode, details));
}
public readonly record struct OpMessage(string Message, short? Id);
public sealed record ApiError(string Message, int? StatusCode, string? Details);