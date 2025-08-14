
using System.Text.Json;

namespace LAB.ApiClient.Helper;

public sealed class ApiResult<T>
{
    public bool IsSuccess { get; init; }
    public int? StatusCode { get; init; }
    public string? Message { get; init; }
    public string? Error { get; init; }
    public Dictionary<string, string[]>? Errors { get; init; }
    public T? Value { get; init; }
    public string? Raw { get; init; }

    public static ApiResult<T> Success(T? val, int? code, string? msg, string? raw = null)
        => new() { IsSuccess = true, StatusCode = code, Message = msg, Value = val, Raw = raw };

    public static ApiResult<T> Fail(string? msg, int? code, string? error = null, Dictionary<string, string[]>? errors = null, string? raw = null)
        => new() { IsSuccess = false, StatusCode = code, Message = msg, Error = error, Errors = errors, Raw = raw };

    public static ApiResult<T> Success(T? val) => Success(val, 200, null, null);
    public static ApiResult<T> Fail(string msg, int? code) => Fail(msg, code, null, null, null);
}

public static class ApiClientHelpers
{
    public static async Task<ApiResult<T>> ReadEnvelopeAsync<T>(HttpResponseMessage res, CancellationToken ct = default)
    {
        var content = await res.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
        var code = (int)res.StatusCode;

        var mediaType = res.Content.Headers.ContentType?.MediaType;
        var looksJson = !string.IsNullOrWhiteSpace(mediaType) && mediaType.Contains("json", StringComparison.OrdinalIgnoreCase);

        if (!looksJson)
        {
            if (res.IsSuccessStatusCode)
            {
                if (typeof(T) == typeof(string))
                {
                    object boxed = content.Trim();
                    return ApiResult<T>.Success((T)boxed, code, null, content);
                }
                return ApiResult<T>.Success(default, code, string.IsNullOrWhiteSpace(content) ? "تمت العملية بنجاح." : content.Trim(), content);
            }
            return ApiResult<T>.Fail(string.IsNullOrWhiteSpace(content) ? $"{code} {res.ReasonPhrase}" : content.Trim(), code, raw: content);
        }

        try
        {
            using var doc = JsonDocument.Parse(content);
            var root = doc.RootElement;

            bool success = root.TryGetProperty("success", out var s) && s.GetBoolean();
            int statusCode = root.TryGetProperty("statusCode", out var sc) && sc.TryGetInt32(out var scv) ? scv : code;
            string? message = root.TryGetProperty("message", out var m) && m.ValueKind == JsonValueKind.String ? m.GetString() : null;
            string? error = root.TryGetProperty("error", out var e) && e.ValueKind == JsonValueKind.String ? e.GetString() : null;

            Dictionary<string, string[]>? errors = null;
            if (root.TryGetProperty("errors", out var errs) && errs.ValueKind == JsonValueKind.Object)
            {
                errors = new();
                foreach (var prop in errs.EnumerateObject())
                {
                    if (prop.Value.ValueKind == JsonValueKind.Array)
                        errors[prop.Name] = prop.Value.EnumerateArray().Where(x => x.ValueKind == JsonValueKind.String).Select(x => x.GetString()!).ToArray();
                }
            }

            T? data = default;
            if (root.TryGetProperty("data", out var d) && d.ValueKind != JsonValueKind.Null)
            {
                if (typeof(T) == typeof(string) && d.ValueKind == JsonValueKind.String)
                {
                    object? str = d.GetString();
                    data = (T?)str;
                }
                else
                {
                    data = JsonSerializer.Deserialize<T>(d.GetRawText());
                }
            }

            if (!success)
            {
                // وداعة للمستخدم في حالة FK
                if (string.IsNullOrWhiteSpace(message) && string.Equals(error, "DbUpdateException", StringComparison.OrdinalIgnoreCase))
                    message = "لا يمكن إتمام العملية بسبب وجود سجلات مرتبطة.";

                return ApiResult<T>.Fail(message ?? "فشل العملية.", statusCode, error, errors, content);
            }

            return ApiResult<T>.Success(data, statusCode, message ?? "تمت العملية بنجاح.", content);
        }
        catch
        {
            if (res.IsSuccessStatusCode)
            {
                if (typeof(T) == typeof(string))
                {
                    object boxed = content.Trim();
                    return ApiResult<T>.Success((T)boxed, code, null, content);
                }
                return ApiResult<T>.Success(default, code, string.IsNullOrWhiteSpace(content) ? "تمت العملية بنجاح." : content.Trim(), content);
            }
            return ApiResult<T>.Fail(string.IsNullOrWhiteSpace(content) ? $"{code} {res.ReasonPhrase}" : content.Trim(), code, raw: content);
        }
    }
}
