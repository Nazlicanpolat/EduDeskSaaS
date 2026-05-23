using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// YARP Gateway servisini ekliyoruz
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

// Ýsteklerde X-Tenant-ID Header kontrolü yapan Güvenlik Katmaný
app.Use(async (context, next) =>
{
    var path = context.Request.Path.Value ?? "";

    // Kayýt ve giriþ iþlemleri hariç, tüm isteklere Tenant-ID zorunluluðu getiriyoruz
    if (!path.Contains("/api/identity/register") &&
        !path.Contains("/api/identity/login") &&
        !context.Request.Headers.ContainsKey("X-Tenant-ID"))
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        await context.Response.WriteAsync("Hata: X-Tenant-ID bilgisi baslikta (Header) bulunmalidir!");
        return;
    }
    await next();
});

app.MapReverseProxy();
app.Run();