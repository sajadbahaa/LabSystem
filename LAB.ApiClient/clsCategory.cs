
using LAB.ApiClient.Data;
using LAB.ApiClient.Helper;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace LAB.ApiClient;

public sealed class clsCategory
{
    private static readonly JsonSerializerOptions _json = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    private static (DateTime when, IReadOnlyList<CategoriesDto> data)? _cache;
    private static readonly TimeSpan _cacheTtl = TimeSpan.FromMinutes(5);

    public static ValueTask<ApiResult<IReadOnlyList<CategoriesDto>>> GetAllAsync(
     CancellationToken ct = default, int timeoutSeconds = 15, bool useCache = true)
    {
        if (useCache && _cache is { } hit && (DateTime.UtcNow - hit.when) < _cacheTtl)
            return ValueTask.FromResult(ApiResult<IReadOnlyList<CategoriesDto>>.Success(hit.data));

        return GetAllNetworkAsync(ct, timeoutSeconds);
    }

    private static async ValueTask<ApiResult<IReadOnlyList<CategoriesDto>>> GetAllNetworkAsync(
        CancellationToken ct, int timeoutSeconds)
    {
        try
        {
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            cts.CancelAfter(TimeSpan.FromSeconds(timeoutSeconds));

            var res = await ApiHttpClient.Client
                .GetAsync("Categories/GetAll", HttpCompletionOption.ResponseHeadersRead, cts.Token)
                .ConfigureAwait(false);

            if (!res.IsSuccessStatusCode)
            {
                var err = await res.Content.ReadAsStringAsync(cts.Token).ConfigureAwait(false);
                return ApiResult<IReadOnlyList<CategoriesDto>>.Fail("Failed to get categories", (int)res.StatusCode, err);
            }

            await using var stream = await res.Content.ReadAsStreamAsync(cts.Token).ConfigureAwait(false);
            var list = await JsonSerializer.DeserializeAsync<IReadOnlyList<CategoriesDto>>(stream, _json, cts.Token)
                       .ConfigureAwait(false) ?? Array.Empty<CategoriesDto>();

            _cache = (DateTime.UtcNow, list);
            return ApiResult<IReadOnlyList<CategoriesDto>>.Success(list);
        }
        catch (TaskCanceledException)
        {
            return ApiResult<IReadOnlyList<CategoriesDto>>.Fail("Request timed out", 408);
        }
        catch (Exception ex)
        {
            return ApiResult<IReadOnlyList<CategoriesDto>>.Fail("Unexpected error", null, ex.Message);
        }
    }

    // ------------------- Get By Id -------------------
    public static async Task<ApiResult<CategoriesDto>> GetByIdAsync(short id, CancellationToken ct = default)
    {
        try
        {
            var res = await ApiHttpClient.Client.GetAsync($"Categories/GetById/{id}", ct);
            if (!res.IsSuccessStatusCode)
            {
                var body = await res.Content.ReadAsStringAsync(ct);
                return ApiResult<CategoriesDto>.Fail("Category not found", (int)res.StatusCode, body);
            }

            var dto = await res.Content.ReadFromJsonAsync<CategoriesDto>(_json, ct);
            return dto is not null
                ? ApiResult<CategoriesDto>.Success(dto)
                : ApiResult<CategoriesDto>.Fail("Category not found", 404);
        }
        catch (TaskCanceledException)
        {
            return ApiResult<CategoriesDto>.Fail("Request timed out", 408);
        }
        catch (Exception ex)
        {
            return ApiResult<CategoriesDto>.Fail("Unexpected error", null, ex.Message);
        }
    }

    // Add:
    public static async Task<ApiResult<short?>> AddAsync(CategoriesDto dto, CancellationToken ct = default)
    {
        //try
        //{
        //    var res = await ApiHttpClient.Client.PostAsJsonAsync("Categories/AddOne", dto, _json, ct).ConfigureAwait(false);

        //    if (!res.IsSuccessStatusCode)
        //    {
        //        var err = await res.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
        //        return ApiResult<OpMessage>.Fail("فشل حفظ التصنيف", (int)res.StatusCode, err);
        //    }

        //    await using var stream = await res.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
        //    short? id = null;

        //    try
        //    {
        //        using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct).ConfigureAwait(false);
        //        var root = doc.RootElement;

        //         if (root.TryGetProperty("categoryID", out var idEl2) && idEl2.TryGetInt16(out var id2))
        //            id = id2;
        //    }
        //    catch
        //    {
        //       return ApiResult<OpMessage>.Fail("خطأ في تحليل البيانات", null, "فشل في قراءة الرسالة أو المعرف من الخادم");
        //    }
        //    InvalidateCache();
        //    return ApiResult<OpMessage>.Success(new OpMessage("تم الحفظ", id));
        //}
        //catch (TaskCanceledException)
        //{
        //    return ApiResult<OpMessage>.Fail("انتهت مهلة الطلب", 408);
        //}
        //catch (Exception ex)
        //{
        //    return ApiResult<OpMessage>.Fail("خطأ غير متوقع", null, ex.Message);
        //}

        try
        {
            var res = await ApiHttpClient.Client.PostAsJsonAsync("Categories/AddOne", dto, _json, ct)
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

    // Update:
    public static async Task<ApiResult<string?>> UpdateAsync(CategoriesDto dto, CancellationToken ct = default)
    {
        //try
        //{
        //    var res = await ApiHttpClient.Client.PutAsJsonAsync("Categories/Update", dto, _json, ct).ConfigureAwait(false);

        //    if (res.StatusCode == HttpStatusCode.NoContent)
        //        return ApiResult<OpMessage>.Success(new OpMessage("تم التعديل", null));

        //    if (!res.IsSuccessStatusCode)
        //    {
        //        var err = await res.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
        //        return ApiResult<OpMessage>.Fail("فشل تعديل التصنيف", (int)res.StatusCode, err);
        //    }

        //    await using var stream = await res.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
        //    string msg = "تم التعديل";

        //    try
        //    {
        //        using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct).ConfigureAwait(false);
        //        if (doc.RootElement.TryGetProperty("message", out var m) && m.ValueKind == JsonValueKind.String)
        //            msg = m.GetString()!.Trim();
        //    }
        //    catch {}
        //    InvalidateCache();
        //    return ApiResult<OpMessage>.Success(new OpMessage(msg, null));
        //}
        //catch (TaskCanceledException)
        //{
        //    return ApiResult<OpMessage>.Fail("انتهت مهلة الطلب", 408);
        //}
        //catch (Exception ex)
        //{
        //    return ApiResult<OpMessage>.Fail("خطأ غير متوقع", null, ex.Message);
        //}

        try
        {
            var res = await ApiHttpClient.Client.PutAsJsonAsync("Categories/Update", dto, _json, ct).ConfigureAwait(false);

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

    // ------------------- Delete -------------------
    public static async Task<ApiResult<string>> DeleteAsync(short id, CancellationToken ct = default)
    {
        try
        {
            var res = await ApiHttpClient.Client.DeleteAsync($"Categories/Delete/{id}", ct);
            if (!res.IsSuccessStatusCode)
            {
                var body = await res.Content.ReadAsStringAsync(ct);
                return ApiResult<string>.Fail("Failed to delete category", (int)res.StatusCode, body);
            }

            var msg = await res.Content.ReadAsStringAsync(ct);
            InvalidateCache();
            return ApiResult<string>.Success(msg);
        }
        catch (TaskCanceledException)
        {
            return ApiResult<string>.Fail("Request timed out", 408);
        }
        catch (Exception ex)
        {
            return ApiResult<string>.Fail("Unexpected error", null, ex.Message);
        }
    }

    public static void InvalidateCache() => _cache = null;
}