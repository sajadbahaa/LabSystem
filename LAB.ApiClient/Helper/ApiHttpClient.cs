using System.Net;
using System.Net.Http.Headers;

namespace LAB.ApiClient.Helper;

public static class ApiHttpClient
{
    private static readonly SocketsHttpHandler _handler = new()
    {
        PooledConnectionLifetime = TimeSpan.FromMinutes(10),
        PooledConnectionIdleTimeout = TimeSpan.FromMinutes(2),
        MaxConnectionsPerServer = 50,
        AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
    };

    private static readonly Lazy<HttpClient> _lazy = new(() =>
    {
        var c = new HttpClient(_handler, disposeHandler: false)
        {
            BaseAddress = new Uri("https://labsystemapi.runasp.net/api/"),
            Timeout = Timeout.InfiniteTimeSpan // نتحكم بالمهلة على مستوى الطلب
        };
        c.DefaultRequestHeaders.Accept.Clear();
        c.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        return c;
    });

    public static HttpClient Client => _lazy.Value;
}
