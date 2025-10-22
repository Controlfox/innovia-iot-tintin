public record TenantDTO (Guid Id, string Name, string Slug);

public class DeviceRegistryClient
{
    private readonly HttpClient _http;
    private readonly string _baseUrl;
    private readonly Dictionary<Guid, string> _slugCache = new();

    public DeviceRegistryClient(HttpClient http, IConfiguration cfg)
    {
        _http = http;
        _baseUrl = cfg.GetSection("DeviceRegistry")["BaseUrl"] ?? "http://localhost:5101";
    }

    public async Task<string> GetTenantSlug(Guid tenantId)
    {
        if (_slugCache.TryGetValue(tenantId, out var slug)) return slug;
        var t = await _http.GetFromJsonAsync<TenantDTO>($"{_baseUrl}/api/tenants/{tenantId}")
            ?? throw new InvalidOperationException($"Tenant {tenantId} not found in deviceregistry");

        _slugCache[tenantId] = t.Slug;
        return t.Slug;
    }
}