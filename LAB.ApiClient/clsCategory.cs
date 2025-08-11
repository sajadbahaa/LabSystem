// LAB.ApiClient/clsCategory.cs
using LAB.ApiClient.Data;
using LAB.ApiClient.Helper;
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

    public static async Task<ApiResult<IReadOnlyList<CategoriesDto>>> GetAllAsync(
        CancellationToken ct = default, int timeoutSeconds = 15, bool useCache = true)
    {
        try
        {
            // كاش اختياري لقراءات ثابتة
            if (useCache && _cache is { } hit && (DateTime.UtcNow - hit.when) < _cacheTtl)
                return ApiResult<IReadOnlyList<CategoriesDto>>.Success(hit.data);

            using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            cts.CancelAfter(TimeSpan.FromSeconds(timeoutSeconds));

            var res = await ApiHttpClient.Client.GetAsync("Categories/GetAll", cts.Token);
            if (!res.IsSuccessStatusCode)
            {
                var body = await res.Content.ReadAsStringAsync(cts.Token);
                return ApiResult<IReadOnlyList<CategoriesDto>>.Fail("Failed to get categories", (int)res.StatusCode, body);
            }

            var list = await res.Content.ReadFromJsonAsync<IReadOnlyList<CategoriesDto>>(_json, cts.Token)
                       ?? [];

            // حدّث الكاش
            if (useCache) _cache = (DateTime.UtcNow, list);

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

    // ------------------- Add New -------------------
    public static async Task<ApiResult<short>> AddAsync(CategoriesDto dto, CancellationToken ct = default)
    {
        try
        {
            var res = await ApiHttpClient.Client.PostAsJsonAsync("Categories/AddOne", dto, _json, ct);
            if (!res.IsSuccessStatusCode)
            {
                var body = await res.Content.ReadAsStringAsync(ct);
                return ApiResult<short>.Fail("Failed to add category", (int)res.StatusCode, body);
            }

            var resultObj = await res.Content.ReadFromJsonAsync<Dictionary<string, short>>(_json, ct);
            if (resultObj != null && resultObj.TryGetValue("CategoryID", out var newId))
                return ApiResult<short>.Success(newId);

            return ApiResult<short>.Fail("Unexpected response format");
        }
        catch (TaskCanceledException)
        {
            return ApiResult<short>.Fail("Request timed out", 408);
        }
        catch (Exception ex)
        {
            return ApiResult<short>.Fail("Unexpected error", null, ex.Message);
        }
    }

    // ------------------- Update -------------------
    public static async Task<ApiResult<string>> UpdateAsync(CategoriesDto dto, CancellationToken ct = default)
    {
        try
        {
            var res = await ApiHttpClient.Client.PutAsJsonAsync("Categories/Update", dto, _json, ct);
            if (!res.IsSuccessStatusCode)
            {
                var body = await res.Content.ReadAsStringAsync(ct);
                return ApiResult<string>.Fail("Failed to update category", (int)res.StatusCode, body);
            }

            var msg = await res.Content.ReadAsStringAsync(ct);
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