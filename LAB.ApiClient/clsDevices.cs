
using System.Text.Json;

namespace LAB.ApiClient;

public class clsDevices
{
    private static readonly JsonSerializerOptions _json = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };
}
