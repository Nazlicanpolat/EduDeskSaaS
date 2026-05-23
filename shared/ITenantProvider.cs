using Microsoft.AspNetCore.Http;

namespace EduDesk.Shared;

public interface ITenantProvider
{
    string? TenantId { get; }
}

public class HttpTenantProvider : ITenantProvider
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public HttpTenantProvider(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string? TenantId =>
        _httpContextAccessor.HttpContext?.Request.Headers["X-Tenant-ID"].ToString();
}