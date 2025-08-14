using LAB.ApiClient.Data;
using LAB.ApiClient.Helper;
using System.Net.Http.Json;
using System.Text.Json;

namespace LAB.ApiClient;

public sealed class clsDevices
{
    private static readonly JsonSerializerOptions _json = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    private static (DateTime when, IReadOnlyList<DevicesDto> data)? _cache;
    private static readonly TimeSpan _cacheTtl = TimeSpan.FromMinutes(5);

    private sealed record IdResponse(short? id);

    public static async ValueTask<ApiResult<IReadOnlyList<DevicesDto>>> GetAllAsync(
     CancellationToken ct = default, int timeoutSeconds = 15, bool useCache = true)
    {
        if (useCache && _cache is { } hit && (DateTime.UtcNow - hit.when) < _cacheTtl)
            return ApiResult<IReadOnlyList<DevicesDto>>.Success(hit.data, 200, "من الكاش");

        try
        {
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            cts.CancelAfter(TimeSpan.FromSeconds(timeoutSeconds));

            var res = await ApiHttpClient.Client
                .GetAsync("Devices/GetAll", HttpCompletionOption.ResponseHeadersRead, cts.Token)
                .ConfigureAwait(false);

            var parsed = await ApiClientHelpers.ReadEnvelopeAsync<IReadOnlyList<DevicesDto>>(res, cts.Token);

            if (parsed.IsSuccess)
            {
                // ✅ ضمن أن Value ليس null عندما نرجع نجاح
                var data = parsed.Value ?? [];
                _cache = (DateTime.UtcNow, data);
                return ApiResult<IReadOnlyList<DevicesDto>>.Success(data, parsed.StatusCode, parsed.Message, parsed.Raw);
            }

            return parsed; // فشل: رجّعه كما هو
        }
        catch (TaskCanceledException)
        {
            return ApiResult<IReadOnlyList<DevicesDto>>.Fail("Request timed out", 408);
        }
        catch (Exception ex)
        {
            return ApiResult<IReadOnlyList<DevicesDto>>.Fail("Unexpected error", null, ex.Message);
        }
    }


    public static async Task<ApiResult<DevicesDto>> GetByID(short id, CancellationToken ct = default)
    {
        try
        {
            var res = await ApiHttpClient.Client.GetAsync($"Devices/GetById/{id}", ct);
            return await ApiClientHelpers.ReadEnvelopeAsync<DevicesDto>(res, ct);
        }
        catch (TaskCanceledException)
        {
            return ApiResult<DevicesDto>.Fail("Request timed out", 408);
        }
        catch (Exception ex)
        {
            return ApiResult<DevicesDto>.Fail("Unexpected error", null, ex.Message);
        }
    }

    public static async Task<ApiResult<short?>> AddAsync(DevicesDto dto, CancellationToken ct = default)
    {
        try
        {
            var res = await ApiHttpClient.Client.PostAsJsonAsync("Devices/Add", dto, _json, ct)
                                                .ConfigureAwait(false);

            var parsed = await ApiClientHelpers.ReadEnvelopeAsync<short>(res, ct);

            if (!parsed.IsSuccess)
                return ApiResult<short?>.Fail(parsed.Message ?? "فشل حفظ الجهاز",
                                              parsed.StatusCode, parsed.Error, parsed.Errors, parsed.Raw);

            InvalidateCache();
            return ApiResult<short?>.Success(parsed.Value, parsed.StatusCode, parsed.Message, parsed.Raw);
        }
        catch (TaskCanceledException)
        {
            return ApiResult<short?>.Fail("Request timed out", 408);
        }
        catch (Exception ex)
        {
            return ApiResult<short?>.Fail("Unexpected error", null, ex.Message);
        }
    }

    public static async Task<ApiResult<string?>> UpdateAsync(DevicesDto dto, CancellationToken ct = default)
    {
        try
        {
            var res = await ApiHttpClient.Client.PutAsJsonAsync("Devices/Update", dto, _json, ct).ConfigureAwait(false);

            var parsed = await ApiClientHelpers.ReadEnvelopeAsync<string>(res, ct);

            if (!parsed.IsSuccess)
                return ApiResult<string?>.Fail(parsed.Message ?? "فشل تحديث الجهاز", parsed.StatusCode, parsed.Error, parsed.Errors, parsed.Raw);

            InvalidateCache();
            var msg = parsed.Message ?? parsed.Value ?? "تم التعديل";
            return ApiResult<string?>.Success(msg, parsed.StatusCode, parsed.Message, parsed.Raw);
        }
        catch (TaskCanceledException)
        {
            return ApiResult<string?>.Fail("Request timed out", 408);
        }
        catch (Exception ex)
        {
            return ApiResult<string?>.Fail("Unexpected error", null, ex.Message);
        }
    }

    public static async Task<ApiResult<string?>> DeleteAsync(short id, CancellationToken ct = default)
    {
        try
        {
            var res = await ApiHttpClient.Client.DeleteAsync($"Devices/Delete/{id}", ct).ConfigureAwait(false);
            var parsed = await ApiClientHelpers.ReadEnvelopeAsync<string>(res, ct);

            if (!parsed.IsSuccess)
                return ApiResult<string?>.Fail(parsed.Message ?? "فشل حذف الجهاز", parsed.StatusCode, parsed.Error, parsed.Errors, parsed.Raw);

            InvalidateCache();
            var msg = parsed.Message ?? parsed.Value ?? "تم الحذف بنجاح.";
            return ApiResult<string?>.Success(msg, parsed.StatusCode, parsed.Message, parsed.Raw);
        }
        catch (TaskCanceledException)
        {
            return ApiResult<string?>.Fail("Request timed out", 408);
        }
        catch (Exception ex)
        {
            return ApiResult<string?>.Fail("Unexpected error", null, ex.Message);
        }
    }

    public static async Task<ApiResult<DevicesDto>> GetByName(string name, CancellationToken ct = default)
    {
        try
        {
            var res = await ApiHttpClient.Client.GetAsync($"Devices/GetByName/{name}", ct);
            return await ApiClientHelpers.ReadEnvelopeAsync<DevicesDto>(res, ct);
        }
        catch (TaskCanceledException)
        {
            return ApiResult<DevicesDto>.Fail("Request timed out", 408);
        }
        catch (Exception ex)
        {
            return ApiResult<DevicesDto>.Fail("Unexpected error", null, ex.Message);
        }
    }

    public static void InvalidateCache() => _cache = null;
}
