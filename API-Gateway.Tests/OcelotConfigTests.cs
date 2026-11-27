using System.Text.Json;
using Xunit;

namespace API_Gateway.Tests;

public class OcelotConfigTests
{
    private static JsonElement Routes()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "ocelot.json");
        return JsonDocument.Parse(File.ReadAllText(path)).RootElement.GetProperty("Routes");
    }

    [Fact]
    public void Every_route_has_qos_timeout_and_breaker()
    {
        var missing = new List<string>();
        foreach (var r in Routes().EnumerateArray())
        {
            var name = r.GetProperty("UpstreamPathTemplate").GetString()!;
            if (!r.TryGetProperty("QoSOptions", out var q)) { missing.Add(name); continue; }
            Assert.True(q.GetProperty("TimeoutValue").GetInt32() >= 1000, name);
            Assert.True(q.GetProperty("ExceptionsAllowedBeforeBreaking").GetInt32() >= 1, name);
            Assert.True(q.GetProperty("DurationOfBreak").GetInt32() >= 1000, name);
        }
        Assert.Empty(missing);
    }

    [Fact]
    public void Gateway_timeout_exceeds_service_total_timeout()
    {
        // services give an outbound call 15 s total; the gateway must not cut the caller earlier
        foreach (var r in Routes().EnumerateArray())
            Assert.True(r.GetProperty("QoSOptions").GetProperty("TimeoutValue").GetInt32() > 15000);
    }
}
